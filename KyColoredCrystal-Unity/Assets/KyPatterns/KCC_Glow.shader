// KCC_Glow.shader - the soft glow of a crystal piece, drawn as a layer over the game's crystal material: the crystal's own
// colour is added, a bit more at the edges. No light source and nothing per frame on the CPU, so it stays cheap.
Shader "KyColoredCrystal/Glow"
{
    Properties
    {
        _Color ("Crystal colour", Color) = (1, 1, 1, 1)
        _Strength ("Strength", Range(0, 1)) = 0.26
        _Rim ("Extra at the edges", Range(0, 1)) = 0.30
    }
    SubShader
    {
        Tags { "Queue" = "Transparent+1" "RenderType" = "Transparent" "IgnoreProjector" = "True" }
        Pass
        {
            Blend One One
            ZWrite Off
            Offset -1, -1
            CGPROGRAM
            #pragma target 3.0
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            #pragma multi_compile_instancing
            #include "UnityCG.cginc"

            UNITY_INSTANCING_BUFFER_START(Props)
                UNITY_DEFINE_INSTANCED_PROP(float4, _Color)
            UNITY_INSTANCING_BUFFER_END(Props)
            float _Strength, _Rim;

            struct v2f
            {
                float4 pos : SV_POSITION;
                float3 normal : TEXCOORD0;
                float3 view : TEXCOORD1;
                UNITY_FOG_COORDS(2)
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            v2f vert(appdata_base v)
            {
                v2f o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_TRANSFER_INSTANCE_ID(v, o);
                o.pos = UnityObjectToClipPos(v.vertex);
                o.normal = UnityObjectToWorldNormal(v.normal);
                o.view = WorldSpaceViewDir(v.vertex);
                UNITY_TRANSFER_FOG(o, o.pos);
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(i);
                float edge = 1 - saturate(abs(dot(normalize(i.normal), normalize(i.view))));
                float3 colour = UNITY_ACCESS_INSTANCED_PROP(Props, _Color).rgb;
                fixed4 result = fixed4(colour * (_Strength + _Rim * edge * edge), 0);
                UNITY_APPLY_FOG_COLOR(i.fogCoord, result, fixed4(0, 0, 0, 0)); // fog hides the glow, it adds no light
                return result;
            }
            ENDCG
        }
    }
    Fallback Off
}