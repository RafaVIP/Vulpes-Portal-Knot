Shader "Knot/HeroPose" {
    Properties {
        _MainTex ("Image",2D)="white" {}
        _Tint ("Tint",Color)=(1,1,1,1)
        _DetailBias ("Texture detail",Float)=0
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
            float _DetailBias;
            struct PoseInput { float4 vertex:POSITION; float2 uv:TEXCOORD0; float2 edge:TEXCOORD1; };
            struct PoseOutput { float4 pos:SV_POSITION; float2 uv:TEXCOORD0; float2 edge:TEXCOORD1; };
            PoseOutput vert(PoseInput v) {
                PoseOutput o;
                o.pos=UnityObjectToClipPos(v.vertex);
                o.uv=v.uv; o.edge=v.edge;
                return o;
            }
            fixed4 frag(PoseOutput i):SV_Target {
                fixed4 pixel=tex2Dbias(_MainTex,float4(i.uv,0,_DetailBias))*_Tint;
                pixel.a*=lerp(1.0,smoothstep(.004,.007,abs(i.edge.x)),i.edge.y);
                return pixel;
            }
            ENDCG
        }
    }
}
