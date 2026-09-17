Shader "AvatarBodyTransparent"
{
	Properties
	{
		ColorTex("Color (RGB)", 2D) = "white" {}		
		IntensityTex("Intensity (RGB)", 2D) = "white" {}
		DecalTex("Decal (RGB)", 2D) = "white" {}
		
		CustomColor1("Custom color 1", Color) = (1,1,1,1)
		CustomColor2("Custom color 2", Color) = (1,1,1,1)
		CustomColor3("Custom color 3", Color) = (1,1,1,1)
		
		Transparency("Transparency", Color) = (1,1,1,1)
	}
	
	SubShader
	{
		Tags { "RenderType" = "Transparent" }

		CGPROGRAM
		#pragma surface surf Lambert nolightmap alpha 
		#pragma only_renderers xbox360
		
		struct Input
		{
			float2 uvColorTex;
			float2 uv2IntensityTex;
			float2 uv3DecalTex;
			float4 color : COLOR;
		};
			
		sampler2D ColorTex;
		sampler2D IntensityTex;
		sampler2D DecalTex;
							
		#include "Avatar.cginc"
							
		void surf (Input IN, inout SurfaceOutput o)
		{		
			float4 result = tex2D(ColorTex, IN.uvColorTex);
			result.rgb = IntensityMap(result.rgb, tex2D(IntensityTex, IN.uv2IntensityTex));
			float4 decal = tex2D(DecalTex, IN.uv3DecalTex);
			result.rgb = lerp(result.rgb, decal.rgb, decal.a);
			result *= IN.color;
			
			o.Albedo = result.rgb;
			o.Alpha = 1 - Transparency.x;
		}
		
		ENDCG
    }
	
	Fallback "Diffuse"
}
