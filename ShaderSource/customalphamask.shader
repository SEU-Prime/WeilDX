Shader "Custom/CustomAlphaMask" {
	Properties {
		[PerRendererData] _MainTex ("Texture", 2D) = "white" {}
		_Color ("Tint", Vector) = (1,1,1,1)
		[Toggle] [PerRendererData] _PixelSnap ("Pixel Snap", Float) = 0
		[PerRendererData] _MaskTex ("Mask Texture", 2D) = "white" {}
		[PerRendererData] _ParentMaskTex ("Parent Mask Texutre", 2D) = "white" {}
		[PerRendererData] _Parent2MaskTex ("Parent2 Mask Texture", 2D) = "white" {}
		[PerRendererData] _StencilComp ("Stencil Comparison", Float) = 8
		[PerRendererData] _Stencil ("Stencil ID", Float) = 0
		[PerRendererData] _StencilOp ("Stencil Operation", Float) = 0
		[PerRendererData] _StencilWriteMask ("Stencil Write Mask", Float) = 255
		[PerRendererData] _StencilReadMask ("Stencil Read Mask", Float) = 255
		[PerRendererData] _ColorMask ("Color Mask", Float) = 15
		[Toggle(UNITY_UI_ALPHACLIP)] _UseUIAlphaClip ("Use Alpha Clip", Float) = 0
	}
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" "CanUseSpriteAtlas"="True" }
        Stencil
        {
            Ref [_Stencil]
            Comp [_StencilComp]
            Pass [_StencilOp]
            ReadMask [_StencilReadMask]
            WriteMask [_StencilWriteMask]
        }
        Cull Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]
        Blend SrcAlpha OneMinusSrcAlpha, One OneMinusSrcAlpha
        ColorMask [_ColorMask]

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_local _ UNITY_UI_CLIP_RECT
            #pragma multi_compile_local _ UNITY_UI_ALPHACLIP
            #pragma multi_compile_local _ UI_WORLD_COORDINATE
            #pragma multi_compile_local _ PIXELSNAP_ON
            #include "UnityCG.cginc"
            #include "UnityUI.cginc"
            sampler2D _MainTex, _MaskTex, _ParentMaskTex, _Parent2MaskTex;
            float4x4 _World, _Parent, _Parent2;
            float4 _MaskTex_ST, _ClipRect;
            fixed4 _Color, _TextureSampleAdd;
            struct Vertex { float4 pos:POSITION; float2 uv:TEXCOORD0; fixed4 color:COLOR; };
            struct Pixel {
                float4 pos:SV_POSITION;
                fixed4 color:COLOR;
                float4 uvLocal:TEXCOORD0;
                float3 mask:TEXCOORD1;
                float3 parent:TEXCOORD2;
                float3 outer:TEXCOORD3;
            };
            // A mask matrix maps the canvas into a unit quad centred on zero.
            // Unbound parent matrices are zero: do not clip against them.
            float3 maskCoord(float4 p) { return float3(p.xy+0.5, p.w); }
            Pixel vert(Vertex v)
            {
                Pixel o;
                o.pos = UnityObjectToClipPos(v.pos);
                #ifdef PIXELSNAP_ON
                    o.pos = UnityPixelSnap(o.pos);
                #endif
                float4 maskPoint = mul(unity_ObjectToWorld, v.pos);
                #ifdef UI_WORLD_COORDINATE
                    float4 screen = ComputeScreenPos(o.pos);
                    maskPoint = float4((screen.xy/screen.w-0.5)*_ScreenParams.xy,0,1);
                #endif
                o.mask = maskCoord(mul(_World, maskPoint));
                o.parent = maskCoord(mul(_Parent, maskPoint));
                o.outer = maskCoord(mul(_Parent2, maskPoint));
                o.color = _Color*v.color;
                o.uvLocal = float4(v.uv,v.pos.xy);
                return o;
            }
            half coverage(float3 coord, half alpha)
            {
                half inside = UnityGet2DClipping(coord.xy,float4(0,0,1,1));
                return lerp(1.0h,inside*alpha,step(0.5,coord.z));
            }
            fixed4 frag(Pixel i):SV_Target
            {
                fixed4 c=(tex2D(_MainTex,i.uvLocal.xy)+_TextureSampleAdd)*i.color;
                float2 maskUV=i.mask.xy*_MaskTex_ST.xy+_MaskTex_ST.zw;
                c.a*=coverage(i.mask,tex2D(_MaskTex,maskUV).a);
                c.a*=coverage(i.parent,tex2D(_ParentMaskTex,i.parent.xy).a);
                c.a*=coverage(i.outer,tex2D(_Parent2MaskTex,i.outer.xy).a);
                #ifdef UNITY_UI_CLIP_RECT
                    c.a*=UnityGet2DClipping(i.uvLocal.zw,_ClipRect);
                #endif
                #ifdef UNITY_UI_ALPHACLIP
                    clip(c.a-0.001);
                #endif
                return c;
            }
            ENDCG
        }
    }
}

