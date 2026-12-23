using System;
using System.Reflection;
using UnityEngine;

public static class ComponentUtility
{
	public static T CopyFrom<T>(this T self, T other) where T : Component
	{
		Type typeFromHandle = typeof(T);
		FieldInfo[] fields = typeFromHandle.GetFields();
		foreach (FieldInfo fieldInfo in fields)
		{
			if (!fieldInfo.IsStatic)
			{
				fieldInfo.SetValue(self, fieldInfo.GetValue(other));
			}
		}
		PropertyInfo[] properties = typeFromHandle.GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			if (propertyInfo.CanWrite && propertyInfo.CanRead && !(propertyInfo.Name == "name"))
			{
				propertyInfo.SetValue(self, propertyInfo.GetValue(other));
			}
		}
		return self;
	}

	public static T AddComponent<T>(this GameObject self, T other) where T : Component
	{
		return self.AddComponent<T>().CopyFrom(other);
	}
}
