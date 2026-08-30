Shader "AshenVeil/Environment/SpriteEdgeFeather"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
        _Feather ("Edge Feather", Range(0.001,0.25)) = 0.12
        [Toggle] _ClipToRoom ("Clip To Room", Float) = 0
        _RoomBoundaryFeather ("Room Boundary Feather", Range(0.01,1.5)) = 0.55
        _RoomYLimits ("Room Y Limits", Vector) = (2.25,-6.55,0,0)
        _RoomXTop ("Room X Top", Vector) = (30.8,49.2,0,0)
        _RoomXBottom ("Room X Bottom", Vector) = (23.8,56.2,0,0)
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
            Name "SpriteEdgeFeather"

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
                float2 worldPosition : TEXCOORD1;
            };

            sampler2D _MainTex;
            fixed4 _Color;
            float _Feather;
            float _ClipToRoom;
            float _RoomBoundaryFeather;
            float4 _RoomYLimits;
            float4 _RoomXTop;
            float4 _RoomXBottom;

            v2f vert(appdata_t input)
            {
                v2f output;
                output.vertex = UnityObjectToClipPos(input.vertex);
                output.texcoord = input.texcoord;
                output.color = input.color * _Color;
                output.worldPosition = mul(unity_ObjectToWorld, input.vertex).xy;
                return output;
            }

            fixed4 frag(v2f input) : SV_Target
            {
                fixed4 source = tex2D(_MainTex, input.texcoord) * input.color;
                float2 edgeDistance = min(input.texcoord, 1.0 - input.texcoord);
                float edge = min(edgeDistance.x, edgeDistance.y);
                source.a *= smoothstep(0.0, max(_Feather, 0.001), edge);

                if (_ClipToRoom > 0.5)
                {
                    float top = _RoomYLimits.x;
                    float bottom = _RoomYLimits.y;
                    float verticalT = saturate((top - input.worldPosition.y)
                        / max(top - bottom, 0.001));
                    float left = lerp(_RoomXTop.x, _RoomXBottom.x, verticalT);
                    float right = lerp(_RoomXTop.y, _RoomXBottom.y, verticalT);
                    float insideDistance = min(top - input.worldPosition.y,
                        min(input.worldPosition.x - left, right - input.worldPosition.x));
                    float roomMask = smoothstep(-_RoomBoundaryFeather,
                        _RoomBoundaryFeather, insideDistance);
                    source.a *= roomMask;
                }
                return source;
            }
            ENDCG
        }
    }
}
