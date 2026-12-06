Shader "Custom/ClueWhiteShadow"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1, 1, 1, 1)
        _Softness ("Shadow Softness (Texels)", Float) = 3.0
    }

    SubShader
    {
        Tags
        {
            "Queue"="Transparent"
            "IgnoreProjector"="True"
            "RenderType"="Transparent"
            "PreviewType"="Plane"
            "CanUseSpriteAtlas"="True"
        }

        Cull Off
        Lighting Off
        ZWrite Off
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata_t
            {
                float4 vertex : POSITION;
                float4 color : COLOR;
                float2 texcoord : TEXCOORD0;
            };

            struct v2f
            {
                float4 vertex : SV_POSITION;
                fixed4 color : COLOR;
                float2 texcoord : TEXCOORD0;
            };

            sampler2D _MainTex;
            float4 _MainTex_TexelSize;
            fixed4 _Color;
            float _Softness;

            v2f vert(appdata_t IN)
            {
                v2f OUT;
                OUT.vertex = UnityObjectToClipPos(IN.vertex);
                OUT.texcoord = IN.texcoord;
                OUT.color = IN.color * _Color;
                return OUT;
            }

            fixed SampleClampedAlpha(float2 uv)
            {
                fixed inside = step(0.0, uv.x) * step(uv.x, 1.0) * step(0.0, uv.y) * step(uv.y, 1.0);
                return tex2D(_MainTex, saturate(uv)).a * inside;
            }

            fixed4 frag(v2f IN) : SV_Target
            {
                float2 d = _MainTex_TexelSize.xy * _Softness;

                fixed a = SampleClampedAlpha(IN.texcoord) * 0.28;
                a += SampleClampedAlpha(IN.texcoord + float2( d.x,  0.0)) * 0.11;
                a += SampleClampedAlpha(IN.texcoord + float2(-d.x,  0.0)) * 0.11;
                a += SampleClampedAlpha(IN.texcoord + float2( 0.0,  d.y)) * 0.11;
                a += SampleClampedAlpha(IN.texcoord + float2( 0.0, -d.y)) * 0.11;
                a += SampleClampedAlpha(IN.texcoord + float2( d.x,  d.y) * 0.707) * 0.07;
                a += SampleClampedAlpha(IN.texcoord + float2(-d.x,  d.y) * 0.707) * 0.07;
                a += SampleClampedAlpha(IN.texcoord + float2( d.x, -d.y) * 0.707) * 0.07;
                a += SampleClampedAlpha(IN.texcoord + float2(-d.x, -d.y) * 0.707) * 0.07;

                fixed4 c;
                c.rgb = IN.color.rgb;
                c.a = saturate(a) * IN.color.a;
                return c;
            }
            ENDCG
        }
    }
}
