Shader "AshenVeil/UI/PlayerVision"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
        _Center ("Vision Center", Vector) = (0.5,0.5,0,0)
        _Radius ("Clear Radius", Range(0,1)) = 0.34
        _Softness ("Edge Softness", Range(0.001,1)) = 0.20
        _Darkness ("Outer Darkness", Range(0,1)) = 0.98
        _Aspect ("Aspect Correction", Float) = 1.35

        _StencilComp ("Stencil Comparison", Float) = 8
        _Stencil ("Stencil ID", Float) = 0
        _StencilOp ("Stencil Operation", Float) = 0
        _StencilWriteMask ("Stencil Write Mask", Float) = 255
        _StencilReadMask ("Stencil Read Mask", Float) = 255
        _ColorMask ("Color Mask", Float) = 15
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

        Stencil
        {
            Ref [_Stencil]
            Comp [_StencilComp]
            Pass [_StencilOp]
            ReadMask [_StencilReadMask]
            WriteMask [_StencilWriteMask]
        }

        Cull Off
        Lighting Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]
        Blend SrcAlpha OneMinusSrcAlpha
        ColorMask [_ColorMask]

        Pass
        {
            Name "PlayerVision"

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
            fixed4 _Color;
            float4 _Center;
            float _Radius;
            float _Softness;
            float _Darkness;
            float _Aspect;

            v2f vert(appdata_t input)
            {
                v2f output;
                output.vertex = UnityObjectToClipPos(input.vertex);
                output.texcoord = input.texcoord;
                output.color = input.color * _Color;
                return output;
            }

            fixed4 frag(v2f input) : SV_Target
            {
                float2 delta = input.texcoord - _Center.xy;
                delta.x *= max(_Aspect, 0.001);
                float distanceFromPlayer = length(delta);
                float darkness = smoothstep(
                    _Radius,
                    _Radius + max(_Softness, 0.001),
                    distanceFromPlayer);
                float sourceAlpha = tex2D(_MainTex, input.texcoord).a;
                return fixed4(0.0, 0.0, 0.0,
                    darkness * _Darkness * input.color.a * sourceAlpha);
            }
            ENDCG
        }
    }
}
