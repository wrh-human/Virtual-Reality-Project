Shader "NightVoyage/Ocean"
{
    Properties
    {
        _DeepColor ("Deep Color", Color) = (0.015, 0.09, 0.16, 1)
        _ShallowColor ("Shallow Color", Color) = (0.04, 0.24, 0.32, 1)
        _FoamColor ("Foam Color", Color) = (0.58, 0.83, 0.88, 1)
        _Smoothness ("Smoothness", Range(0,1)) = 0.82
        _WaveHeight ("Wave Height", Float) = 0.32
        _WaveSpeed ("Wave Speed", Float) = 0.32
        _Storm ("Storm", Range(0,1)) = 0
        _AmbientStorm ("Ambient Storm", Range(0,1)) = 0
    }

    SubShader
    {
        Tags { "RenderType"="Opaque" "Queue"="Geometry" }
        LOD 250

        CGPROGRAM
        #pragma surface surf Standard fullforwardshadows vertex:vert
        #pragma target 3.0

        fixed4 _DeepColor;
        fixed4 _ShallowColor;
        fixed4 _FoamColor;
        half _Smoothness;
        float _WaveHeight;
        float _WaveSpeed;
        float _Storm;
        float _AmbientStorm;

        struct Input
        {
            float3 worldPos;
            float waveMask;
        };

        void vert(inout appdata_full v, out Input o)
        {
            UNITY_INITIALIZE_OUTPUT(Input, o);
            float3 world = mul(unity_ObjectToWorld, v.vertex).xyz;
            float t = _Time.y * _WaveSpeed;
            float waveA = sin(world.x * 0.23 + t * 2.1) * 0.36;
            float waveB = sin(world.z * 0.18 - t * 1.65) * 0.28;
            float waveC = sin((world.x + world.z) * 0.41 + t * 3.1) * 0.18;
            float swell = (waveA + waveB + waveC) * _WaveHeight;
            v.vertex.y += swell;
            o.waveMask = saturate((waveA + waveB + waveC) * 0.9 + 0.5);
        }

        void surf(Input IN, inout SurfaceOutputStandard o)
        {
            float bands = sin((IN.worldPos.x + IN.worldPos.z) * 1.4 + _Time.y * 2.2) * 0.5 + 0.5;
            float stormTint = saturate(_Storm);
            fixed3 water = lerp(_DeepColor.rgb, _ShallowColor.rgb, IN.waveMask * 0.62);
            water = lerp(water, water * 0.43, stormTint);
            float foam = smoothstep(0.84, 1.0, IN.waveMask + bands * 0.12);
            o.Albedo = lerp(water, _FoamColor.rgb * 0.58, foam * (0.12 + stormTint * 0.38));
            o.Metallic = 0.08;
            o.Smoothness = _Smoothness;
            o.Emission = water * (0.04 + _AmbientStorm * 0.025);
            o.Alpha = 1;
        }
        ENDCG
    }
    FallBack "Standard"
}
