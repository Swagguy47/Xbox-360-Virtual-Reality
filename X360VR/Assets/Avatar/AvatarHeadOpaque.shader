Shader "AvatarHeadOpaque"
{
	Properties
	{
		// Keep these so existing materials using this shader don't lose
		// their material properties.
		SkinFeaturesTex("Skin Features (RGB)", 2D) = "white" {}
		FacialHairTex("Facial Hair (RGB)", 2D) = "white" {}
		EyeBrowTex("Eye Brow (RGB)", 2D) = "white" {}
		EyeTex("Eye Texture (RGB)", 2D) = "white" {}
		MouthTex("Mouth (RGB)", 2D) = "white" {}
		EyeShadowTex("Eye Shadow (RGB)", 2D) = "white" {}

		CustomColor1("Custom Color 1", Color) = (1,1,1,1)
		CustomColor2("Custom Color 2", Color) = (1,1,1,1)
		CustomColor3("Custom Color 3", Color) = (1,1,1,1)

		SkinTone("Skin Tone", Color) = (1,1,1,1)
		Hair("Hair", Color) = (1,1,1,1)
		MouthTone("Mouth Tone", Color) = (1,1,1,1)
		IrisTone("Iris Tone", Color) = (1,1,1,1)
		EyeBrowTone("EyeBrow Tone", Color) = (1,1,1,1)
		EyeShadowTone("Eye Shadow Tone", Color) = (1,1,1,1)
		FacialHair("Facial Hair", Color) = (1,1,1,1)
		SkinFeature1Tone("Skin Feature1 Tone", Color) = (1,1,1,1)
		SkinFeature2Tone("Skin Feature2 Tone", Color) = (1,1,1,1)
	}

	SubShader
	{
		Tags { "RenderType" = "Opaque" }

		CGPROGRAM

		#pragma surface surf Lambert nolightmap addshadow
		#pragma only_renderers xbox360

		struct Input
		{
			float4 color : COLOR;
			// Intentionally empty.
			//
			// The original shader requested UV channels 0-5,
			// which can produce unsupported input semantics
			// with the Xbox 360 shader compiler.
		}; 

		void surf(Input IN, inout SurfaceOutput o)
		{
			// We don't care about the avatar appearance.
			// Just render it as a plain opaque white surface.
			//o.Albedo = float3(1.0, 1.0, 1.0);
			o.Albedo *= IN.color;
			o.Alpha = 1.0;
		}

		ENDCG
	}

	Fallback "Diffuse"
}