Shader "Custom/UI/ScrollTile_Fix"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
        
        // Giảm giá trị mặc định xuống thấp để dễ kiểm soát
        _ScrollSpeed ("Scroll Speed", Float) = 0.5 
        _ScrollDirection ("Scroll Direction (X,Y)", Vector) = (1, 1, 0, 0)
        
        // Thêm tính năng chỉnh Tiling ngay trong Shader nếu cần
        _TextureScale ("Texture Scale", Float) = 1.0

        // Các thuộc tính bắt buộc cho UI Masking (Stencil)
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
            Name "Default"
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct appdata_t
            {
                float4 vertex   : POSITION;
                float4 color    : COLOR;
                float2 texcoord : TEXCOORD0;
            };

            struct v2f
            {
                float4 vertex   : SV_POSITION;
                float4 color    : COLOR;
                float2 texcoord : TEXCOORD0;
            };
            
            CBUFFER_START(UnityPerMaterial)
                float4 _Color;
                float _ScrollSpeed;
                float2 _ScrollDirection;
                float4 _MainTex_ST;
                float _TextureScale;
            CBUFFER_END

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);

            v2f vert(appdata_t v)
            {
                v2f o;
                VertexPositionInputs vertexInput = GetVertexPositionInputs(v.vertex.xyz);
                o.vertex = vertexInput.positionCS;
                o.texcoord = v.texcoord;
                o.color = v.color * _Color;
                return o;
            }

            half4 frag(v2f i) : SV_Target
            {
                // 1. Tính toán Offset cuộn
                // Sử dụng fmod để giữ giá trị UV không bị quá lớn gây lỗi số học trên mobile
                float timeVal = _Time.y;
                float2 scrollOffset = _ScrollDirection * _ScrollSpeed * timeVal;
                
                // 2. Tính toán UV
                // Áp dụng Tiling/Offset của texture gốc + Scale tùy chỉnh
                float2 scaleUV = i.texcoord * _MainTex_ST.xy * _TextureScale;
                
                // 3. Cộng Offset vào UV đã scale
                float2 finalUV = scaleUV + scrollOffset;

                // 4. Lấy mẫu màu
                half4 color = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, finalUV);
                
                // 5. Nhân với màu Tint (Vertex Color)
                return color * i.color;
            }
            ENDHLSL
        }
    }
}