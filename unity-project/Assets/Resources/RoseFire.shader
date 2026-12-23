Shader "Knot/RoseFire" {
 Properties {
  [PerRendererData] _MainTex ("Sprite", 2D) = "white" {}
  _Clock ("Arena seconds", Float) = 0
  _Heat ("_Heat", Float) = 0
 }
 SubShader {
  Tags { "Queue"="Transparent" "RenderType"="Transparent" }
  Cull Off ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
  Pass {
   CGPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #include "UnityCG.cginc"
   sampler2D _MainTex;
   float _Clock, _Heat;
   struct V { float4 pos:SV_POSITION; float2 uv:TEXCOORD0; fixed4 color:COLOR; };
   V vert(appdata_full v) {
    V o;
    o.pos=UnityObjectToClipPos(v.vertex);
    o.uv=v.texcoord.xy;
    o.color=v.color;
    return o;
   }
   fixed4 frag(V i):SV_Target {
    float2 uv=i.uv;
    float t=_Clock;

    float2 p=uv*2-1;
    float r=length(p);
    float a=atan2(p.y,p.x+.00001);
    float spiral=a*3-5*t+9*r;
    float w=sin(spiral)+.44*sin(2*spiral+3*t)+.33*sin(11*a-4*t);
    float flame=saturate(1-r*1.22+.17*w)*(1-smoothstep(.72,1,r));
    float veil=pow(saturate(1-abs(r-.52-.084*w)*7),2);
    float core=1-smoothstep(.06,.36,r+.025*w);
    float3 c=lerp(float3(1,.035,.18),float3(1,.6,.81),saturate(flame+.34*veil));
    c=lerp(c,float3(1,1,1),saturate(core*1.6));
    return fixed4(c,saturate(core+flame*.72+veil*.48)*i.color.a);
   }
   ENDCG
  }
 }
}
