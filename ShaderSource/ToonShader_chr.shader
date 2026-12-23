Shader "ToonShader_chr" {
	Properties {
		_ASEOutlineColor ("Outline Color", Vector) = (1,1,1,0)
		_ASEOutlineWidth ("Outline Width", Float) = 0
		_TextureSample0 ("Texture Sample 0", 2D) = "white" {}
		_Tint ("Tint", Vector) = (1,1,1,0)
		_ShadowSharp ("ShadowSharp", Float) = 0
		_ShadowRange ("ShadowRange", Float) = 0
		[HideInInspector] _texcoord ("", 2D) = "white" {}
		[HideInInspector] __dirty ("", Float) = 1
	    [HideInInspector] _ZWrite ("Depth write", Float) = 1
    }
    SubShader {
        Tags { "RenderType"="Opaque" "Queue"="Geometry" }
        Pass {
            ZWrite [_ZWrite]
            Blend SrcAlpha OneMinusSrcAlpha, One OneMinusSrcAlpha
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            sampler2D _TextureSample0;
            float4 _TextureSample0_ST;
            half4 _Tint;
            struct Varyings {
                float4 position : SV_POSITION;
                float2 uv : TEXCOORD0;
            };
            Varyings vert(appdata_base v) {
                Varyings o;
                o.position = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.texcoord.xy, _TextureSample0);
                return o;
            }
            half4 frag(Varyings i) : SV_Target {
                half4 c = tex2D(_TextureSample0, i.uv);
                // These FBX materials store a zero fourth component in the RGB tint.
                c.rgb *= _Tint.rgb;
                clip(c.a - 0.001h);
                return c;
            }
            ENDCG
        }
    }
}
