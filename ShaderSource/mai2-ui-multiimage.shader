Shader "MAI2/UI/MultiImage" {
	Properties {
		[PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
		_MaskTex ("Mask Texture", 2D) = "white" {}
		_Color ("Tint", Vector) = (1,1,1,1)
		_AddColor ("AddColor", Vector) = (0,0,0,1)
		_FillColor ("Fill Color", Vector) = (0,0,0,0)
		[MaterialToggle] _AddOn ("Add On", Float) = 0
		[MaterialToggle] _FillOn ("Fill On", Float) = 0
		[MaterialToggle] _DecalMaskOn ("DM On", Float) = 0
		_SrcBlend ("_SrcBlend", Float) = 5
		_DstBlend ("_DstBlend", Float) = 10
		_BlendOp ("_BlendOp", Float) = 0
		_StencilComp ("Stencil Comparison", Float) = 8
		_Stencil ("Stencil ID", Float) = 0
		_StencilOp ("Stencil Operation", Float) = 0
		_StencilWriteMask ("Stencil Write Mask", Float) = 255
		_StencilReadMask ("Stencil Read Mask", Float) = 255
		_ColorMask ("Color Mask", Float) = 15
		[Toggle(UNITY_UI_ALPHACLIP)] _UseUIAlphaClip ("Use Alpha Clip", Float) = 0
	}
	 SubShader {
 Tags {"Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" "CanUseSpriteAtlas"="True"}
 Stencil {Ref [_Stencil] Comp [_StencilComp] Pass [_StencilOp] ReadMask [_StencilReadMask] WriteMask [_StencilWriteMask]}
 Cull Off ZWrite Off ZTest [unity_GUIZTestMode]
 Blend [_SrcBlend] [_DstBlend], One OneMinusSrcAlpha
 BlendOp [_BlendOp]
 ColorMask [_ColorMask]
 Pass {
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #pragma multi_compile_local _ _MODE_MASK _MODE_DECAL _MODE_DEBUG
 #pragma multi_compile_local _ UNITY_UI_CLIP_RECT
 #pragma multi_compile_local _ UNITY_UI_ALPHACLIP
 #include "UnityCG.cginc"
 #include "UnityUI.cginc"
 struct V {float4 pos:POSITION; float2 uv:TEXCOORD0; float2 mask:TEXCOORD1; fixed4 color:COLOR;};
 struct F {float4 pos:SV_POSITION; float2 uv:TEXCOORD0; float2 mask:TEXCOORD1; fixed4 color:COLOR; float2 local:TEXCOORD2;};
 sampler2D _MainTex,_MaskTex;
 fixed4 _Color,_TextureSampleAdd,_AddColor,_FillColor;
 float4 _ClipRect;
 float _AddOn,_FillOn,_DecalMaskOn;
 F vert(V v){
 F o; o.pos=UnityObjectToClipPos(v.pos); o.local=v.pos.xy; o.uv=v.uv; o.mask=v.mask; o.color=v.color; return o;
 }
 fixed4 frag(F i):SV_Target{
 fixed4 c=tex2D(_MainTex,i.uv)+_TextureSampleAdd;
 fixed4 m=tex2D(_MaskTex,i.mask)*_Color;
 #if defined(_MODE_DECAL)
 c.rgb=lerp(c.rgb,m.rgb,m.a);
 if(_DecalMaskOn<0.5) c.a+=m.a*(1-c.a);
 #elif defined(_MODE_DEBUG)
 c=m;
 #else
 c.a*=m.a;
 #endif
 if(_FillOn>0.5)c.rgb=lerp(c.rgb,_FillColor.rgb,_FillColor.a);
 if(_AddOn>0.5)c.rgb+=_AddColor.rgb*_AddColor.a;
 c*=i.color;
 #ifdef UNITY_UI_CLIP_RECT
 c.a*=UnityGet2DClipping(i.local,_ClipRect);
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

