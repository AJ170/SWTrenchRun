using UnityEngine;

[RequireComponent(typeof(Detonator))]
[AddComponentMenu("Detonator/Glow")]
public class DetonatorGlow : DetonatorComponent
{
	private float _baseSize = 1f;

	private float _baseDuration = 3f;

	private Vector3 _baseVelocity = _baseVelocity;

	private Color _baseColor = Color.black;

	private float _scaledDuration;

	private GameObject _glow;

	private DetonatorBurstEmitter _glowEmitter;

	public Material glowMaterial;

	public Vector3 velocity;

	public override void Init()
	{
		FillMaterials(wipe: false);
		BuildGlow();
	}

	public void FillMaterials(bool wipe)
	{
		if (!glowMaterial || wipe)
		{
			glowMaterial = MyDetonator().glowMaterial;
		}
	}

	public void BuildGlow()
	{
		_glow = new GameObject("Glow");
		_glowEmitter = (DetonatorBurstEmitter)_glow.AddComponent("DetonatorBurstEmitter");
		_glow.transform.parent = base.transform;
		_glow.transform.localPosition = localPosition;
		_glowEmitter.material = glowMaterial;
		_glowEmitter.exponentialGrowth = false;
		_glowEmitter.useExplicitColorAnimation = true;
	}

	public void UpdateGlow()
	{
		Transform transform = _glow.transform;
		Vector3 localPosition = base.localPosition;
		Vector3 b = new Vector3(size, size, size);
		transform.localPosition = Vector3.Scale(localPosition, b);
		_glowEmitter.color = base.color;
		_glowEmitter.duration = duration;
		_glowEmitter.timeScale = timeScale;
		_glowEmitter.count = 1f;
		_glowEmitter.particleSize = 65f;
		_glowEmitter.sizeVariation = 0f;
		_glowEmitter.velocity = new Vector3(0f, 0f, 0f);
		_glowEmitter.startRadius = 0f;
		_glowEmitter.sizeGrow = 0f;
		_glowEmitter.size = size;
		_glowEmitter.explodeDelayMin = explodeDelayMin;
		_glowEmitter.explodeDelayMax = explodeDelayMax;
		Color color = base.color;
		Color b2 = new Color(0.5f, 0.1f, 0.1f, 1f);
		Color color2 = Color.Lerp(color, b2, 0.5f);
		color2.a = 0.9f;
		Color color3 = base.color;
		Color b3 = new Color(0.6f, 0.3f, 0.3f, 1f);
		Color color4 = Color.Lerp(color3, b3, 0.5f);
		color4.a = 0.8f;
		Color color5 = base.color;
		Color b4 = new Color(0.7f, 0.3f, 0.3f, 1f);
		Color color6 = Color.Lerp(color5, b4, 0.5f);
		color6.a = 0.5f;
		Color color7 = base.color;
		Color b5 = new Color(0.4f, 0.3f, 0.4f, 1f);
		Color color8 = Color.Lerp(color7, b5, 0.5f);
		color8.a = 0.2f;
		Color color9 = new Color(0.1f, 0.1f, 0.4f, 0f);
		_glowEmitter.colorAnimation[0] = color2;
		_glowEmitter.colorAnimation[1] = color4;
		_glowEmitter.colorAnimation[2] = color6;
		_glowEmitter.colorAnimation[3] = color8;
		_glowEmitter.colorAnimation[4] = color9;
	}

	private void Update()
	{
	}

	public void Reset()
	{
		FillMaterials(wipe: true);
		on = true;
		size = _baseSize;
		duration = _baseDuration;
		explodeDelayMin = 0f;
		explodeDelayMax = 0f;
		color = _baseColor;
		velocity = _baseVelocity;
	}

	public override void Explode()
	{
		if (!(detailThreshold > detail) && on)
		{
			UpdateGlow();
			_glowEmitter.Explode();
		}
	}
}
