Shader "Knot/HeroPose" {
    Properties {
        _MainTex ("Image",2D)="white" {}
        _Tint ("Tint",Color)=(1,1,1,1)
        _DetailBias ("Texture detail",Float)=0
        _HeroFrame ("Playable silhouette UV bounds",Vector)=(0,0,0,0)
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
            float4 _HeroFrame;
            float4 _MainTex_TexelSize;
            struct PoseInput { float4 vertex:POSITION; float2 uv:TEXCOORD0; float2 edge:TEXCOORD1; };
            struct PoseOutput { float4 pos:SV_POSITION; float2 uv:TEXCOORD0; float2 edge:TEXCOORD1; };
            PoseOutput vert(PoseInput v) {
                PoseOutput o;
                o.pos=UnityObjectToClipPos(v.vertex);
                o.uv=v.uv; o.edge=v.edge;
                return o;
            }
            fixed4 frag(PoseOutput i):SV_Target {
                fixed4 pixel=tex2Dbias(_MainTex,float4(i.uv,0,_DetailBias));
                // A narrow ink edge separates the hero from blossoms and crystals.
                // Portraits and enemy rigs share the shader but leave the bounds unset.
                if (_HeroFrame.z>0) {
                    float2 dx=ddx(i.uv)*1.5, dy=ddy(i.uv)*1.5;
                    float2 lo=_HeroFrame.xy+.5*_MainTex_TexelSize.xy;
                    float2 hi=_HeroFrame.zw-.5*_MainTex_TexelSize.xy;
                    float cover=max(max(tex2D(_MainTex,clamp(i.uv+dx,lo,hi)).a,tex2D(_MainTex,clamp(i.uv-dx,lo,hi)).a),
                                    max(tex2D(_MainTex,clamp(i.uv+dy,lo,hi)).a,tex2D(_MainTex,clamp(i.uv-dy,lo,hi)).a));
                    float ink=(1-pixel.a)*cover*.85;
                    pixel.rgb=lerp(pixel.rgb,float3(.055,.027,.11),ink/max(pixel.a+ink,.001));
                    pixel.a+=ink;
                }
                pixel*=_Tint;
                pixel.a*=lerp(1.0,smoothstep(.004,.007,abs(i.edge.x)),i.edge.y);
                return pixel;
            }
            ENDCG
        }
    }
}
