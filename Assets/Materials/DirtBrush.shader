Shader "Hidden/DirtBrush"
{
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        Pass
        {
            ZTest Always Cull Off ZWrite Off
            Blend One Zero

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata { float4 vertex:POSITION; float2 uv:TEXCOORD0; };
            struct v2f { float4 pos:SV_POSITION; float2 uv:TEXCOORD0; };

            v2f vert(appdata v){ v2f o; o.pos = UnityObjectToClipPos(v.vertex); o.uv = v.uv; return o; }

            // Source: current mask (bound by Graphics.Blit)
            sampler2D _MainTex;

            // x,y = center (0..1), z = radius in UV, w = strength (+add / -erase)
            float4 _Brush;

            fixed4 frag(v2f i) : SV_Target
            {
                float2 uv = i.uv;
                float d = length(uv - _Brush.xy) / max(_Brush.z, 1e-6);
                float falloff = saturate(1.0 - d);         // 1 at center -> 0 at edge
                float oldVal = tex2D(_MainTex, uv).r;
                float newVal = saturate(oldVal + _Brush.w * falloff);
                return fixed4(newVal, 0, 0, 1);
            }
            ENDCG
        }
    }
}
