Shader "NightVoyage/Sail Cloth"
{
    Properties
    {
        _Color ("Color", Color) = (0.88, 0.75, 0.52, 1)
        _Emission ("Emission", Color) = (0.18, 0.11, 0.04, 1)
        _Rim ("Rim", Color) = (0.34, 0.42, 0.48, 1)
    }

    SubShader
    {
        Tags { "RenderType"="Opaque" "Queue"="Geometry" }
        Cull Off

        CGPROGRAM
        #pragma surface surf Lambert vertex:vert

        fixed4 _Color;
        fixed4 _Emission;
        fixed4 _Rim;

        struct Input
        {
            float3 viewDir;
            float wave;
        };

        void vert(inout appdata_full v, out Input o)
        {
            UNITY_INITIALIZE_OUTPUT(Input, o);
            float ripple = sin(v.vertex.y * 5.2 + _Time.y * 1.8) * 0.035;
            v.vertex.z += ripple;
            o.wave = ripple;
        }

        void surf(Input IN, inout SurfaceOutput o)
        {
            float rim = 1.0 - saturate(dot(normalize(IN.viewDir), o.Normal));
            o.Albedo = _Color.rgb + IN.wave * 0.35;
            o.Emission = _Emission.rgb + rim * _Rim.rgb * 0.18;
            o.Alpha = 1;
        }
        ENDCG
    }
    FallBack "Diffuse"
}
