using Boo.Lang;
using Boo.Lang.Runtime;
using System;
using System.Collections;
using System.Reflection;
using UnityEngine;
using UnityScript.Lang;

[Serializable]
public class EventDispatcher : MonoBehaviour
{
	private static EventDispatcher instance;

	private static Hashtable registeredListeners = new Hashtable();

	public static void dispatchEvent(string eventName, object data)
	{
		string text = null;
		UnityScript.Lang.Array array = (UnityScript.Lang.Array)RuntimeServices.Coerce(registeredListeners[eventName], typeof(UnityScript.Lang.Array));
		for (double num = 0.0; num < (double)array.length; num += 1.0)
		{
			ListenerObject listenerObject = (ListenerObject)RuntimeServices.Coerce(array[checked((int)num)], typeof(ListenerObject));
			if (!RuntimeServices.EqualityOperator(listenerObject, null))
			{
				Type type = listenerObject.listener.GetType();
				MethodInfo method = type.GetMethod(listenerObject.methodName);
				if (method != null)
				{
					method.Invoke(listenerObject.listener, new object[1]
					{
						data
					});
				}
				else
				{
					UnityEngine.Debug.Log("Could not locate a method named " + listenerObject.methodName);
				}
			}
		}
	}

	public static void addEventListener(string eventName, object listenerObj, string methodName)
	{
		if (RuntimeServices.EqualityOperator(registeredListeners, null))
		{
			registeredListeners = new Hash();
		}
		if (RuntimeServices.EqualityOperator(registeredListeners[eventName], null))
		{
			registeredListeners[eventName] = new UnityScript.Lang.Array();
		}
		UnityScript.Lang.Array array = (UnityScript.Lang.Array)RuntimeServices.Coerce(registeredListeners[eventName], typeof(UnityScript.Lang.Array));
		ListenerObject listenerObject = new ListenerObject();
		listenerObject.listener = listenerObj;
		listenerObject.methodName = methodName;
		array.push(listenerObject);
	}

	public static void removeEventListener(string eventName, object listenerObj, string methodName)
	{
		UnityScript.Lang.Array array = (UnityScript.Lang.Array)RuntimeServices.Coerce(registeredListeners[eventName], typeof(UnityScript.Lang.Array));
		checked
		{
			for (double num = array.length - 1; num >= 0.0; num = unchecked(num - 1.0))
			{
				ListenerObject listenerObject = (ListenerObject)RuntimeServices.Coerce(array[(int)num], typeof(ListenerObject));
				if (RuntimeServices.EqualityOperator(listenerObject.listener, listenerObj) && listenerObject.methodName == methodName)
				{
					array.splice((int)num, 1);
				}
			}
		}
	}

	public void Main()
	{
	}
}
