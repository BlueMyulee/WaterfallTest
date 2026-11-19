Shader "UI/TwoColorFlow"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)

        _ColorA ("Left Color", Color) = (0.847,1.0,0.184,1)
        _ColorB ("Right Color", Color) = (0.208,0.949,0.910,1)
        [Enum(Horizontal,0,Vertical,1)] _FlowDirection ("Flow Direction", Float) = 0
        _FlowSpeed ("Flow Speed (0 = Static)", Range(-3,3)) = 0
        _Opacity ("Opacity", Range(0,1)) = 1

        // Standard Unity uGUI masking support.
        _StencilComp ("Stencil Comparison", Float) = 8
        _Stencil ("Stencil ID", Float) = 0
        _StencilOp ("Stencil Operation", Float) = 0
        _StencilWriteMask ("Stencil Write Mask", Float) = 255
        _StencilReadMask ("Stencil Read Mask", Float) = 255
        _ColorMask ("Color Mask", Float) = 15
        [Toggle(UNITY_UI_ALPHACLIP)] _UseUIAlphaClip ("Use Alpha Clip", Float) = 0
    }

    SubShader
    {
        Tags
        {
            "Queue" = "Transparent"
            "IgnoreProjector" = "True"
            "RenderType" = "Transparent"
            "PreviewType" = "Plane"
            "CanUseSpriteAtlas" = "True"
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
            Name "Default"
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 2.0
            #pragma multi_compile_local _ UNITY_UI_CLIP_RECT
            #pragma multi_compile_local _ UNITY_UI_ALPHACLIP

            #include "UnityCG.cginc"
            #include "UnityUI.cginc"

            struct appdata_t
            {
                float4 vertex : POSITION;
                float4 color : COLOR;
                float2 texcoord : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct v2f
            {
                float4 vertex : SV_POSITION;
                fixed4 color : COLOR;
                float2 uv : TEXCOORD0;
                float4 worldPosition : TEXCOORD1;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            sampler2D _MainTex;
            fixed4 _TextureSampleAdd;
            fixed4 _Color;
            fixed4 _ColorA;
            fixed4 _ColorB;
            float _FlowSpeed;
            float _FlowDirection;
            // Set globally by UIUnscaledShaderTime.cs; no material changes needed.
            float _UIFlowRealTime;
            float _UIFlowUseRealTime;
            float _Opacity;
            float4 _ClipRect;

            v2f vert(appdata_t v)
            {
                v2f o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.worldPosition = v.vertex;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.texcoord;
                o.color = v.color * _Color;
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                // Sprite provides the SHAPE (alpha); shader supplies both colors.
                // This prevents the original sprite's yellow/cyan RGB from
                // multiplying and distorting the new gradient colors.
                fixed4 sprite = tex2D(_MainTex, i.uv) + _TextureSampleAdd;

                // Horizontal uses UV.x; Vertical uses UV.y (bottom to top).
                float coord = (_FlowDirection > 0.5) ? i.uv.y : i.uv.x;
                float t = smoothstep(0.0, 1.0, saturate(coord));

                // Animated: seamless travelling color transition with no
                // hard 'frac' reset line through the image.
                if (abs(_FlowSpeed) > 0.0001)
                {
                    float timeValue = (_UIFlowUseRealTime > 0.5) ? _UIFlowRealTime : _Time.y;
                    float phase = (coord - 0.5) * UNITY_PI + timeValue * _FlowSpeed;
                    t = 0.5 + 0.5 * sin(phase);
                }

                fixed4 gradient = lerp(_ColorA, _ColorB, t);
                fixed4 result;
                result.rgb = gradient.rgb * i.color.rgb;
                result.a = sprite.a * gradient.a * i.color.a * _Opacity;

                #ifdef UNITY_UI_CLIP_RECT
                result.a *= UnityGet2DClipping(i.worldPosition.xy, _ClipRect);
                #endif

                #ifdef UNITY_UI_ALPHACLIP
                clip(result.a - 0.001);
                #endif

                return result;
            }
            ENDCG
        }
    }

    Fallback Off
}
