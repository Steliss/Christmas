Shader "MiniGame/CleanDogDry"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        [PerRendererData] _DryMask ("Dry Mask", 2D) = "black" {}
        [PerRendererData] _MiddleTex ("Middle", 2D) = "white" {}
        [PerRendererData] _DryTex ("Dry", 2D) = "white" {}
        _MiddleRect ("Middle Rect", Vector) = (0, 0, 1, 1)
        _DryRect ("Dry Rect", Vector) = (0, 0, 1, 1)
        _HasMiddle ("Has Middle", Float) = 0
        _LocalRect ("Local Rect", Vector) = (0, 0, 0, 0)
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
            #pragma vertex DryVert
            #pragma fragment DryFrag
            #pragma multi_compile_instancing
            #pragma multi_compile _ ETC1_EXTERNAL_ALPHA
            #include "UnitySprites.cginc"

            sampler2D _DryMask, _MiddleTex, _DryTex;
            float4 _MiddleRect, _DryRect;
            float _HasMiddle;
            float4 _LocalRect;

            struct DryVaryings
            {
                float4 vertex : SV_POSITION;
                fixed4 color : COLOR;
                float2 spriteUv : TEXCOORD0;
                float2 surfaceUv : TEXCOORD1;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            DryVaryings DryVert(appdata_t input)
            {
                UNITY_SETUP_INSTANCE_ID(input);
                DryVaryings output;
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);

                float4 flipped = UnityFlipSprite(input.vertex.xyz, _Flip);
                output.vertex = UnityObjectToClipPos(flipped);
                output.color = input.color * _Color * _RendererColor;
                output.spriteUv = input.texcoord;
                output.surfaceUv = (input.vertex.xy - _LocalRect.xy) / max(_LocalRect.zw, 0.00001);
                return output;
            }

            fixed4 Premultiply(fixed4 c)
            {
                c.rgb *= c.a;
                return c;
            }

            fixed4 DryFrag(DryVaryings input) : SV_Target
            {
                fixed4 wet = Premultiply(SampleSpriteTexture(input.spriteUv));
                float2 uv = input.surfaceUv;
                // Before initialization the renderer only has the wet sprite.
                half amount = _LocalRect.z > 0 ? tex2D(_DryMask, uv).a : 0;
                fixed4 dry = Premultiply(tex2D(_DryTex, _DryRect.xy + uv * _DryRect.zw));
                fixed4 result = lerp(wet, dry, amount);
                if (_HasMiddle > 0.5)
                {
                    fixed4 mid = Premultiply(tex2D(_MiddleTex, _MiddleRect.xy + uv * _MiddleRect.zw));
                    result = lerp(lerp(wet, mid, saturate(amount * 2)), dry, saturate(amount * 2 - 1));
                }
                return result * Premultiply(input.color);
            }
            ENDCG
        }
    }
}
