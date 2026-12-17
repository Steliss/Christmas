Shader "MiniGame/CleaningDirt"
{
    Properties
    {
        [PerRendererData] _ObjectTex ("Object Sprite", 2D) = "black" {}

        _DirtTex ("Dirt Texture", 2D) = "white" {}
        _DirtColor ("Dirt Color", Color) = (0.35, 0.25, 0.15, 0.8)
        _DirtTiling ("Dirt Tiling", Float) = 1

        _CleanMask ("Clean Mask", 2D) = "white" {}

        // xy: 스프라이트 로컬 영역의 최솟값
        // zw: 스프라이트 로컬 영역의 크기
        _LocalRect ("Local Rect", Vector) = (-0.5, -0.5, 1, 1)

        _DirtOffset ("Dirt Offset", Vector) = (0, 0, 0, 0)
    }

    SubShader
    {
        Tags
        {
            "Queue" = "Transparent"
            "RenderType" = "Transparent"
            "IgnoreProjector" = "True"
            "CanUseSpriteAtlas" = "True"
            "DisableBatching" = "True"
        }

        Cull Off
        Lighting Off
        ZWrite Off

        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM

            #pragma vertex Vert
            #pragma fragment Frag

            #include "UnityCG.cginc"

            sampler2D _ObjectTex;
            sampler2D _DirtTex;
            sampler2D _CleanMask;

            fixed4 _DirtColor;
            float _DirtTiling;
            float4 _LocalRect;
            float4 _DirtOffset;

            struct AppData
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
                fixed4 color : COLOR;
            };

            struct VertexToFragment
            {
                float4 position : SV_POSITION;
                float2 spriteUV : TEXCOORD0;
                float2 dirtUV : TEXCOORD1;
                float2 maskUV : TEXCOORD2;
                fixed4 color : COLOR;
            };

            VertexToFragment Vert(AppData input)
            {
                VertexToFragment output;

                output.position = UnityObjectToClipPos(input.vertex);
                output.spriteUV = input.uv;
                output.color = input.color;

                // 물건의 로컬 좌표를 기준으로 얼룩 무늬 반복
                output.dirtUV =
                    input.vertex.xy * _DirtTiling + _DirtOffset.xy;

                // 물건의 로컬 영역을 0~1 마스크 좌표로 변환
                float2 rectSize = max(
                    _LocalRect.zw,
                    float2(0.0001, 0.0001)
                );

                output.maskUV =
                    (input.vertex.xy - _LocalRect.xy) / rectSize;

                return output;
            }

            fixed4 Frag(VertexToFragment input) : SV_Target
            {
                fixed objectAlpha =
                    tex2D(_ObjectTex, input.spriteUV).a;

                fixed4 dirt =
                    tex2D(_DirtTex, input.dirtUV);

                fixed maskValue =
                    tex2D(_CleanMask, input.maskUV).r;

                fixed4 result;

                result.rgb = dirt.rgb * _DirtColor.rgb;

                result.a =
                    objectAlpha
                    * dirt.a
                    * _DirtColor.a
                    * maskValue
                    * input.color.a;

                return result;
            }

            ENDCG
        }
    }
}
