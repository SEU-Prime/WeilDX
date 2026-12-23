Shader "ToonShader_obj" {
	Properties {
		_ASEOutlineColor ("Outline Color", Vector) = (0.03137255,0,0.4156863,0)
		_ASEOutlineWidth ("Outline Width", Float) = 0
		_TextureSample0 ("Texture Sample 0", 2D) = "white" {}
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
                clip(c.a - 0.001h);
                return c;
            }
            ENDCG
        }
    }
}
