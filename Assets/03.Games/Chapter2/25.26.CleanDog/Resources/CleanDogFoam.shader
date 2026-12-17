Shader "MiniGame/CleanDogFoam"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _FoamTex ("Foam Texture", 2D) = "white" {}
        _CleanMask ("Remaining Foam Mask", 2D) = "white" {}
        _LocalRect ("Local Rect", Vector) = (0, 0, 1, 1)
        [HideInInspector] _Color ("Tint", Color) = (1, 1, 1, 1)
        [HideInInspector] _RendererColor ("Renderer Color", Color) = (1, 1, 1, 1)
        [HideInInspector] _Flip ("Flip", Vector) = (1, 1, 1, 1)
        [PerRendererData] _AlphaTex ("External Alpha", 2D) = "white" {}
        [PerRendererData] _EnableExternalAlpha ("Enable External Alpha", Float) = 0
    }

    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" "PreviewType"="Plane" "DisableBatching"="True" }
        Cull Off
        Lighting Off
        ZWrite Off
        Blend One OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma vertex FoamVert
            #pragma fragment FoamFrag
            #pragma multi_compile_instancing
            #pragma multi_compile _ ETC1_EXTERNAL_ALPHA
            #include "UnitySprites.cginc"

            sampler2D _FoamTex;
            sampler2D _CleanMask;
            float4 _LocalRect;

            struct FoamVaryings
            {
                float4 vertex : SV_POSITION;
                fixed4 color : COLOR;
                float2 spriteUv : TEXCOORD0;
                float2 surfaceUv : TEXCOORD1;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            FoamVaryings FoamVert(appdata_t input)
            {
                UNITY_SETUP_INSTANCE_ID(input);
                FoamVaryings output;
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);

                float4 flipped = UnityFlipSprite(input.vertex.xyz, _Flip);
                output.vertex = UnityObjectToClipPos(flipped);
                output.color = input.color * _Color * _RendererColor;
                output.spriteUv = input.texcoord;
                // 뒤집기 전 로컬 좌표를 써서 거품과 판정 격자가 함께 뒤집히도록 한다.
                output.surfaceUv = (input.vertex.xy - _LocalRect.xy) / _LocalRect.zw;
                return output;
            }

            fixed4 FoamFrag(FoamVaryings input) : SV_Target
            {
                fixed4 foam = tex2D(_FoamTex, input.surfaceUv) * input.color;
                fixed silhouette = SampleSpriteTexture(input.spriteUv).a;
                fixed remaining = tex2D(_CleanMask, input.surfaceUv).a;
                foam.a *= silhouette * remaining;
                foam.rgb *= foam.a;
                return foam;
            }
            ENDCG
        }
    }
}
