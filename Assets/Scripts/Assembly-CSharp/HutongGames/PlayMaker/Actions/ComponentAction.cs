using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	public abstract class ComponentAction<T> : FsmStateAction where T : Component
	{
		protected GameObject cachedGameObject;

		protected T cachedComponent;

		protected Rigidbody rigidbody
		{
			get
			{
				return cachedComponent as Rigidbody;
			}
		}

		protected Rigidbody2D rigidbody2d
		{
			get
			{
				return cachedComponent as Rigidbody2D;
			}
		}

		protected Renderer renderer
		{
			get
			{
				return cachedComponent as Renderer;
			}
		}

		protected Animation animation
		{
			get
			{
				return cachedComponent as Animation;
			}
		}

		protected AudioSource audio
		{
			get
			{
				return cachedComponent as AudioSource;
			}
		}

		protected Camera camera
		{
			get
			{
				return cachedComponent as Camera;
			}
		}

		protected GUIText guiText
		{
			get
			{
				return cachedComponent as GUIText;
			}
		}

		protected GUITexture guiTexture
		{
			get
			{
				return cachedComponent as GUITexture;
			}
		}

		protected Light light
		{
			get
			{
				return cachedComponent as Light;
			}
		}

		protected bool UpdateCache(GameObject go)
		{
			if (go == null)
			{
				return false;
			}
			if (cachedComponent == null || cachedGameObject != go)
			{
				cachedComponent = go.GetComponent<T>();
				cachedGameObject = go;
				if (cachedComponent == null)
				{
					LogWarning("Missing component: " + typeof(T).FullName + " on: " + go.name);
				}
			}
			return cachedComponent != null;
		}
	}
}
