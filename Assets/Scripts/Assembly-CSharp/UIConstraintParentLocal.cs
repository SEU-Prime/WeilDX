using UnityEngine;

[ExecuteAlways]
[DisallowMultipleComponent]
public class UIConstraintParentLocal : MonoBehaviour
{
	public enum ConstraintMode
	{
		Driven,
		Offset
	}

	[Header("Constraint Settings")]
	[SerializeField]
	private RectTransform target;

	[SerializeField]
	private ConstraintMode mode = ConstraintMode.Offset;

	[Header("Sync Options")]
	[SerializeField]
	private bool syncPosition = true;

	[SerializeField]
	private bool syncRotation = true;

	[SerializeField]
	private bool syncScale = true;

	[Header("Offset Settings (Offsetモード用)")]
	[SerializeField]
	private Vector3 positionOffset;

	[SerializeField]
	private Vector3 rotationOffset;

	[SerializeField]
	private Vector3 scaleOffset = Vector3.one;

	private RectTransform self;

	private void OnEnable()
	{
		self = GetComponent<RectTransform>();
		if (!(target == null) && !(self == null))
		{
			CaptureParentLikeOffset();
			ApplyConstraint();
		}
	}

	private void LateUpdate()
	{
		ApplyConstraint();
	}

	private void CaptureParentLikeOffset()
	{
		if (!(target == null) && !(self == null))
		{
			positionOffset = target.InverseTransformPoint(self.position);
			rotationOffset = (Quaternion.Inverse(target.rotation) * self.rotation).eulerAngles;
			Vector3 lossyScale = target.lossyScale;
			Vector3 lossyScale2 = self.lossyScale;
			scaleOffset = new Vector3(SafeDiv(lossyScale2.x, lossyScale.x), SafeDiv(lossyScale2.y, lossyScale.y), SafeDiv(lossyScale2.z, lossyScale.z));
		}
	}

	private void ApplyConstraint()
	{
		if (target == null || self == null)
		{
			return;
		}
		if (mode == ConstraintMode.Driven)
		{
			if (syncPosition)
			{
				self.position = target.position;
			}
			if (syncRotation)
			{
				self.rotation = target.rotation;
			}
			if (syncScale)
			{
				Vector3 vector = (self.parent ? self.parent.lossyScale : Vector3.one);
				Vector3 localScale = new Vector3(SafeDiv(target.lossyScale.x, vector.x), SafeDiv(target.lossyScale.y, vector.y), SafeDiv(target.lossyScale.z, vector.z));
				self.localScale = localScale;
			}
		}
		else if (mode == ConstraintMode.Offset)
		{
			Vector3 position = target.TransformPoint(positionOffset);
			Quaternion rotation = target.rotation * Quaternion.Euler(rotationOffset);
			Vector3 vector2 = Vector3.Scale(target.lossyScale, scaleOffset);
			if (syncPosition)
			{
				self.position = position;
			}
			if (syncRotation)
			{
				self.rotation = rotation;
			}
			if (syncScale)
			{
				Vector3 vector3 = (self.parent ? self.parent.lossyScale : Vector3.one);
				self.localScale = new Vector3(SafeDiv(vector2.x, vector3.x), SafeDiv(vector2.y, vector3.y), SafeDiv(vector2.z, vector3.z));
			}
		}
	}

	private float SafeDiv(float a, float b)
	{
		if (!Mathf.Approximately(b, 0f))
		{
			return a / b;
		}
		return 0f;
	}
}
