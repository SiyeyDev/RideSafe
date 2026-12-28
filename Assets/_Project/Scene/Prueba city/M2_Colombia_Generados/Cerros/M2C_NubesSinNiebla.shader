// Nubes del fondo: textura con alfa, sin luz y sin niebla. Compatible con XR single-pass instanced.
Shader "RideSafe/Nubes Fondo Sin Niebla"
{
    Properties { _MainTex ("Textura", 2D) = "white" {} _Color ("Color", Color) = (1,1,1,0.8) }
    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent-50" "RenderPipeline"="UniversalPipeline" "IgnoreProjector"="True" }
        Pass
        {
            Name "Unlit"
            Cull Off ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);
            CBUFFER_START(UnityPerMaterial) float4 _MainTex_ST; half4 _Color; CBUFFER_END
            struct A { float4 pos:POSITION; float2 uv:TEXCOORD0; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct V { float4 pos:SV_POSITION; float2 uv:TEXCOORD0; UNITY_VERTEX_OUTPUT_STEREO };
            V vert(A i){ V o; UNITY_SETUP_INSTANCE_ID(i); UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.pos=TransformObjectToHClip(i.pos.xyz); o.uv=TRANSFORM_TEX(i.uv,_MainTex); return o; }
            half4 frag(V i):SV_Target { half4 t=SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,i.uv); return half4(_Color.rgb*t.rgb, _Color.a*t.a); }
            ENDHLSL
        }
    }
}
