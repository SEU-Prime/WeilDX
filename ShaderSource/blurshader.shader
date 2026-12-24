Shader "Custom/BlurShader" {
	Properties {
		_MainTex ("2D Texture", 2D) = "white" {}
		_BlurIntensity ("BlurIntensity", Range(0, 1)) = 0
		_StencilComp ("Stencil Comparison", Float) = 8
		_Stencil ("Stencil ID", Float) = 0
		_StencilOp ("Stencil Operation", Float) = 0
		_StencilWriteMask ("Stencil Write Mask", Float) = 255
		_StencilReadMask ("Stencil Read Mask", Float) = 255
		_ColorMask ("Color Mask", Float) = 15
	}
	
    SubShader {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" }
        GrabPass { "_SDGBBlurSource" }
        Stencil {
            Ref [_Stencil]
            Comp [_StencilComp]
            Pass [_StencilOp]
            ReadMask [_StencilReadMask]
            WriteMask [_StencilWriteMask]
        }
        ZWrite Off
        ZTest [unity_GUIZTestMode]
        Cull Off
        Blend SrcAlpha OneMinusSrcAlpha, One OneMinusSrcAlpha
        ColorMask [_ColorMask]
        Pass {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_local _ UNITY_UI_CLIP_RECT
            #include "UnityCG.cginc"
            #include "UnityUI.cginc"
            sampler2D _MainTex, _SDGBBlurSource;
            float4 _SDGBBlurSource_TexelSize, _ClipRect;
            float _BlurIntensity;
            struct Output {
                float4 pos : SV_POSITION;
                float4 uvPos : TEXCOORD0;
                float4 grab : TEXCOORD1;
                fixed4 color : COLOR;
            };
            Output vert(appdata_full v) {
                Output o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.grab = ComputeGrabScreenPos(o.pos);
                o.uvPos = float4(v.texcoord.xy, v.vertex.xy);
                o.color = v.color;
                return o;
            }
            half4 frag(Output i) : SV_Target {
                // GrabPass captures the camera viewport, not the surrounding letterbox.
                float2 pixel = abs(_SDGBBlurSource_TexelSize.xy);
                float2 uv = i.grab.xy / i.grab.w;
                float2 d = pixel * (12.0 * saturate(_BlurIntensity));
                uv = clamp(uv, d + 0.5 * pixel, 1.0 - d - 0.5 * pixel);
                half3 sum = 4 * tex2D(_SDGBBlurSource, uv).rgb;
                sum += 2 * (tex2D(_SDGBBlurSource,uv+float2(d.x,0)).rgb + tex2D(_SDGBBlurSource,uv-float2(d.x,0)).rgb);
                sum += 2 * (tex2D(_SDGBBlurSource,uv+float2(0,d.y)).rgb + tex2D(_SDGBBlurSource,uv-float2(0,d.y)).rgb);
                sum += tex2D(_SDGBBlurSource,uv+d).rgb + tex2D(_SDGBBlurSource,uv-d).rgb;
                sum += tex2D(_SDGBBlurSource,uv+float2(d.x,-d.y)).rgb + tex2D(_SDGBBlurSource,uv-float2(d.x,-d.y)).rgb;
                half alpha = i.color.a * tex2D(_MainTex,i.uvPos.xy).a * saturate(_BlurIntensity * 10);
                #ifdef UNITY_UI_CLIP_RECT
                alpha *= UnityGet2DClipping(i.uvPos.zw, _ClipRect);
                #endif
                return half4(sum * (1.0h / 16.0h) * i.color.rgb, alpha);
            }
            ENDCG
        }
    }
}
