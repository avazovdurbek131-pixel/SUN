Shader "MinecraftUltimate/TriplanarVoxelPBR"
{
    Properties { _MainTex ("4K Texture Atlas", 2D) = "white" {} _Smoothness ("Smoothness", Range(0, 1)) = 0.25 }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        CGPROGRAM
        #pragma surface surf Standard fullforwardshadows
        sampler2D _MainTex; half _Smoothness;
        struct Input { float2 uv_MainTex; };
        void surf (Input IN, inout SurfaceOutputStandard o) { fixed4 c = tex2D(_MainTex, IN.uv_MainTex); o.Albedo = c.rgb; o.Smoothness = _Smoothness; }
        ENDCG
    }
    FallBack "Diffuse"
}
