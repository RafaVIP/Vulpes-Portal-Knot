Shader "Knot/HeroPose" {
    Properties {
        _MainTex ("Image",2D)="white" {}
        _Tint ("Tint",Color)=(1,1,1,1)
        _Src ("Source",Float)=5
        _Dst ("Destination",Float)=10
    }
    SubShader {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" }
        Pass {
            Cull Off ZWrite Off ZTest Always
            Blend [_Src] [_Dst]
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            sampler2D _MainTex;
            fixed4 _Tint;
            struct PoseInput { float4 vertex:POSITION; float2 uv:TEXCOORD0; };
            struct PoseOutput { float4 pos:SV_POSITION; float2 uv:TEXCOORD0; };
            PoseOutput vert(PoseInput v) {
                PoseOutput o;
                o.pos=UnityObjectToClipPos(v.vertex);
                o.uv=v.uv;
                return o;
            }
            fixed4 frag(PoseOutput i):SV_Target { return tex2D(_MainTex,i.uv)*_Tint; }
            ENDCG
        }
    }
}