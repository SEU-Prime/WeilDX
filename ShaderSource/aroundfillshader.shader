Shader "Custom/AroundFillShade" {
 Properties {
  [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
  _Color ("Tint", Color) = (1,1,1,1)
  [MaterialToggle] PixelSnap ("Pixel snap", Float) = 0
  _Amount ("Amount", Range(0,1)) = 1
  [HideInInspector] _RendererColor ("RendererColor", Color) = (1,1,1,1)
  [HideInInspector] _Flip ("Flip", Vector) = (1,1,1,1)
  [PerRendererData] _AlphaTex ("External Alpha", 2D) = "white" {}
  [PerRendererData] _EnableExternalAlpha ("Enable External Alpha", Float) = 0
 }
 SubShader {
  Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" "CanUseSpriteAtlas"="False" }
  Cull Off Lighting Off ZWrite Off
  Blend One OneMinusSrcAlpha
  Pass {
   CGPROGRAM
   #pragma vertex SpriteVert
   #pragma fragment RadialFrag
   #pragma multi_compile_instancing
   #pragma multi_compile _ PIXELSNAP_ON
   #pragma multi_compile _ ETC1_EXTERNAL_ALPHA
   #include "UnitySprites.cginc"
   float _Amount;
   fixed4 RadialFrag(v2f input) : SV_Target {
    // Standalone ring sprites: clockwise from 12 o'clock. SpriteVert handles flipX.
    float2 p = input.texcoord.xy - 0.5;
    float phase = frac(atan2(p.x, p.y) * 0.15915494309 + 1.0);
    if (_Amount <= 0.0 || phase > saturate(_Amount)) discard;
    // SpriteFrag samples the sprite alpha and premultiplies the tinted RGB once.
    return SpriteFrag(input);
   }
   ENDCG
  }
 }
}
