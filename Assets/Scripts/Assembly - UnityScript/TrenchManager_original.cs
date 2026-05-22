using Boo.Lang;
using Boo.Lang.Runtime;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityScript.Lang;

[Serializable]
public class TrenchManager_original : MonoBehaviour
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class createObstacle_0024452 : GenericGenerator<WaitForSeconds>
	{
		internal TileSet _0024panel1343;

		internal TrenchManager_original _0024self_1344;

		public createObstacle_0024452(TileSet panel, TrenchManager_original self_)
		{
			_0024panel1343 = panel;
			_0024self_1344 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024panel1343, _0024self_1344);
		}
	}

	public GameObject left0;

	public GameObject left1;

	public GameObject left2;

	public GameObject left3;

	public GameObject left4;

	public GameObject left5;

	public GameObject left6;

	public GameObject right0;

	public GameObject right1;

	public GameObject right2;

	public GameObject right3;

	public GameObject right4;

	public GameObject right5;

	public GameObject right6;

	public GameObject bottom0;

	public GameObject bottom1;

	public GameObject bottom2;

	public GameObject bottom3;

	public GameObject bottom4;

	public GameObject obs0;

	public GameObject obs1;

	public GameObject obs2;

	public GameObject obs3;

	public GameObject obs4;

	public GameObject obs5;

	public GameObject obs6;

	public GameObject obs7;

	public Camera mainCamera;

	public GameObject PlayerXwing;

	public GameObject LaserManager;

	public GameObject steam;

	public GameObject spotLight;

	public GameObject mainLight;

	public UnityScript.Lang.Array leftAry;

	public UnityScript.Lang.Array rightAry;

	public UnityScript.Lang.Array bottomAry;

	public UnityScript.Lang.Array obsAry;

	public UnityScript.Lang.Array obstaclesActiveCache;

	public UnityScript.Lang.Array obstaclesInactiveCache;

	public UnityScript.Lang.Array textures;

	public UnityScript.Lang.Array panels;

	public double cZIndex;

	public GameObject trenchContainer;

	public bool addColliders;

	public bool createNewObstacle;

	private UnityScript.Lang.Array trenchList;

	private GameObject trenchContainer_0;

	private GameObject leftSideContainer;

	private GameObject rightSideContainer;

	private GameObject leftCollision;

	private GameObject bottomCollision;

	private GameObject rightCollision;

	private GameObject trenchContainer_1;

	private GameObject trenchContainer_2;

	public float trenchContainerLength;

	public int scaleFactor;

	public float leftSideDistanceMultiplier;

	public float bottomSideDistanceMultiplier;

	public float rightSideDistanceMultiplier;

	private static TrenchManager_original instance;

	public TrenchManager_original()
	{
		leftAry = new UnityScript.Lang.Array();
		rightAry = new UnityScript.Lang.Array();
		bottomAry = new UnityScript.Lang.Array();
		obsAry = new UnityScript.Lang.Array();
		obstaclesActiveCache = new UnityScript.Lang.Array();
		obstaclesInactiveCache = new UnityScript.Lang.Array();
		textures = new UnityScript.Lang.Array();
		panels = new UnityScript.Lang.Array();
		cZIndex = 0.0;
		addColliders = false;
		createNewObstacle = false;
		trenchList = new UnityScript.Lang.Array();
		trenchContainerLength = 222f;
		scaleFactor = 10;
		leftSideDistanceMultiplier = 5f;
		bottomSideDistanceMultiplier = 5f;
		rightSideDistanceMultiplier = 5f;
	}

	public void Start()
	{
	}

	public void createTrench()
	{
		leftAry.Push(left0);
		leftAry.Push(left1);
		leftAry.Push(left4);
		leftAry.Push(left5);
		leftAry.Push(left6);
		rightAry.Push(right0);
		rightAry.Push(right1);
		rightAry.Push(right4);
		rightAry.Push(right5);
		rightAry.Push(right6);
		bottomAry.Push(bottom0);
		bottomAry.Push(bottom1);
		bottomAry.Push(bottom3);
		bottomAry.Push(bottom4);
		obsAry.Push(obs0);
		obsAry.Push(obs1);
		int width = Screen.width;
		int height = Screen.height;
		float num = (float)width * 0.5f;
		float num2 = (float)height * 0.5f;
		trenchContainer_0 = new GameObject();
		leftSideContainer = new GameObject();
		rightSideContainer = new GameObject();
		leftCollision = new GameObject();
		bottomCollision = new GameObject();
		rightCollision = new GameObject();
		leftCollision.name = "leftCollision";
		rightCollision.name = "rightCollision";
		bottomCollision.name = "bottomCollision";
		for (int i = 0; i < 8; i = checked(i + 1))
		{
			GameObject gameObject = createTrenchSection(i);
			gameObject.transform.parent = trenchContainer_0.transform;
		}
		leftSideContainer.transform.parent = trenchContainer_0.transform;
		rightSideContainer.transform.parent = trenchContainer_0.transform;
		leftCollision.transform.parent = trenchContainer_0.transform;
		rightCollision.transform.parent = trenchContainer_0.transform;
		bottomCollision.transform.parent = trenchContainer_0.transform;
		leftSideContainer.name = "leftCombinedChildren";
		rightSideContainer.name = "rightCombinedChildren";
		leftSideContainer.AddComponent("CombineChildren");
		rightSideContainer.AddComponent("CombineChildren");
		BoxCollider boxCollider = (BoxCollider)leftCollision.AddComponent("BoxCollider");
		boxCollider.center = new Vector3(-10f, 3f, 110f);
		boxCollider.size = new Vector3(1f, 30f, 220f);
		boxCollider.material.dynamicFriction = 0.2f;
		boxCollider.material.staticFriction = 0.3f;
		boxCollider = (BoxCollider)rightCollision.AddComponent("BoxCollider");
		boxCollider.center = new Vector3(10f, 3f, 110f);
		boxCollider.size = new Vector3(1f, 30f, 220f);
		boxCollider.material.dynamicFriction = 0.2f;
		boxCollider.material.staticFriction = 0.3f;
		boxCollider = (BoxCollider)bottomCollision.AddComponent("BoxCollider");
		boxCollider.center = new Vector3(0f, -11f, 110f);
		boxCollider.size = new Vector3(20f, 1f, 220f);
		boxCollider.material.dynamicFriction = 0.2f;
		boxCollider.material.staticFriction = 0.3f;
		int num3 = 2;
		Vector3 localScale = trenchContainer_0.transform.localScale;
		localScale.z = num3;
		Vector3 vector2 = trenchContainer_0.transform.localScale = localScale;
		trenchContainer_1 = (GameObject)UnityEngine.Object.Instantiate(trenchContainer_0);
		trenchContainer_1.transform.Translate(0f, 0f, trenchContainerLength);
		trenchContainer_2 = (GameObject)UnityEngine.Object.Instantiate(trenchContainer_0);
		trenchContainer_2.transform.Translate(0f, 0f, trenchContainerLength * 2f);
		trenchContainer_0.name = "trenchContainer_0";
		trenchContainer_1.name = "trenchContainer_1";
		trenchContainer_2.name = "trenchContainer_2";
		trenchList.push(trenchContainer_0);
		trenchList.push(trenchContainer_1);
		trenchList.push(trenchContainer_2);
		TrenchCreationCompleteEvent trenchCreationCompleteEvent = new TrenchCreationCompleteEvent();
		trenchCreationCompleteEvent.trenchContainer_0 = trenchContainer_0;
		trenchCreationCompleteEvent.trenchContainer_1 = trenchContainer_1;
		trenchCreationCompleteEvent.trenchContainer_2 = trenchContainer_2;
		EventDispatcher.dispatchEvent(EventTypes.EVENT_TRENCH_CREATION_COMPLETE, trenchCreationCompleteEvent);
	}

	public void test()
	{
		UnityEngine.Debug.Log("TEST CALLED");
	}

	public void FixedUpdate()
	{
		dealWithUpdatingPanels();
	}

	public void dealWithUpdatingPanels()
	{
		TileSet panel = (TileSet)RuntimeServices.Coerce(panels[0], typeof(TileSet));
		GameObject gameObject = (GameObject)RuntimeServices.Coerce(trenchList[0], typeof(GameObject));
		Vector3 position = gameObject.transform.position;
		float num = position.z + trenchContainerLength;
		Vector3 position2 = PlayerXwing.transform.position;
		if (!(position2.z < num))
		{
			trenchList.push(trenchList.shift());
			Vector3 position3 = gameObject.transform.position;
			float z = position3.z + trenchContainerLength * 3f;
			Vector3 position4 = gameObject.transform.position;
			position4.z = z;
			Vector3 vector2 = gameObject.transform.position = position4;
			if (createNewObstacle && obstaclesInactiveCache.length > 0)
			{
				StartCoroutine_Auto(createObstacle(panel));
			}
			TrenchSectionMoveEvent trenchSectionMoveEvent = new TrenchSectionMoveEvent();
			trenchSectionMoveEvent.trench = gameObject;
			EventDispatcher.dispatchEvent(EventTypes.EVENT_TRENCH_SECTION_MOVED, trenchSectionMoveEvent);
		}
	}

	public IEnumerator createObstacle(TileSet panel)
	{
		return new createObstacle_0024452(panel, this).GetEnumerator();
	}

	public void createObstaclesCache()
	{
		checked
		{
			for (int i = 0; i < obsAry.length; i++)
			{
				for (int j = 0; j < 5; j++)
				{
					GameObject gameObject = (GameObject)UnityEngine.Object.Instantiate((UnityEngine.Object)RuntimeServices.Coerce(obsAry[i], typeof(UnityEngine.Object)), new Vector3(0f, 0f, 0f), Quaternion.identity);
					if (addColliders)
					{
						gameObject.AddComponent(typeof(MeshCollider));
					}
					Transform transform = gameObject.transform;
					obstaclesInactiveCache.push(gameObject);
				}
			}
		}
	}

	public void destroyObstacle(TileSet obs)
	{
		for (int i = 0; i < obstaclesActiveCache.length; i = checked(i + 1))
		{
			if (RuntimeServices.EqualityOperator(obstaclesActiveCache[i], obs.obstacle))
			{
				obstaclesActiveCache.RemoveAt(i);
				break;
			}
		}
		obstaclesInactiveCache.push(obs.obstacle);
		obs.obstacle = null;
	}

	public GameObject createTrenchSection(int index)
	{
		Panel panel = new Panel(1);
		Panel panel2 = new Panel(0);
		Panel panel3 = new Panel(2);
		Transform transform = panel.getTransform();
		Transform transform2 = panel2.getTransform();
		Transform transform3 = panel3.getTransform();
		setScale(transform);
		setScale(transform2);
		setScale(transform3);
		Vector3 position = transform.position;
		float x = position.x;
		Vector3 localScale = transform.localScale;
		float x2 = x - localScale.x * leftSideDistanceMultiplier;
		Vector3 position2 = transform.position;
		position2.x = x2;
		Vector3 vector2 = transform.position = position2;
		Vector3 position3 = transform2.position;
		float y = position3.y;
		Vector3 localScale2 = transform2.localScale;
		float y2 = y - localScale2.x * bottomSideDistanceMultiplier;
		Vector3 position4 = transform2.position;
		position4.y = y2;
		Vector3 vector4 = transform2.position = position4;
		Vector3 position5 = transform3.position;
		float x3 = position5.x;
		Vector3 localScale3 = transform3.localScale;
		float x4 = x3 + localScale3.x * rightSideDistanceMultiplier;
		Vector3 position6 = transform3.position;
		position6.x = x4;
		Vector3 vector6 = transform3.position = position6;
		Vector3 position7 = transform.position;
		float y3 = position7.y + 2f;
		Vector3 position8 = transform.position;
		position8.y = y3;
		Vector3 vector8 = transform.position = position8;
		Vector3 position9 = transform3.position;
		float y4 = position9.y + 2f;
		Vector3 position10 = transform3.position;
		position10.y = y4;
		Vector3 vector10 = transform3.position = position10;
		TileSet tileSet = new TileSet(transform, transform3, transform2, index, leftSideContainer.transform, rightSideContainer.transform);
		panels.push(tileSet);
		return tileSet.parent;
	}

	public void setScale(Transform obj)
	{
		int num = scaleFactor;
		Vector3 localScale = obj.localScale;
		localScale.x = num;
		Vector3 vector2 = obj.localScale = localScale;
		int num2 = scaleFactor;
		Vector3 localScale2 = obj.localScale;
		localScale2.y = num2;
		Vector3 vector4 = obj.localScale = localScale2;
		int num3 = scaleFactor;
		Vector3 localScale3 = obj.localScale;
		localScale3.z = num3;
		Vector3 vector6 = obj.localScale = localScale3;
	}

	public void resetTrench()
	{
		checked
		{
			for (int i = 0; i < panels.length; i++)
			{
				TileSet tileSet = (TileSet)RuntimeServices.Coerce(panels[i], typeof(TileSet));
				tileSet.setIndex(i);
				if ((bool)tileSet.obstacle)
				{
					destroyObstacle(tileSet);
				}
			}
			if (obstaclesActiveCache.length > 0)
			{
				for (int i = 0; i < obstaclesActiveCache.length; i++)
				{
					GameObject value = (GameObject)RuntimeServices.Coerce(obstaclesActiveCache[i], typeof(GameObject));
					obstaclesActiveCache.RemoveAt(i);
					obstaclesInactiveCache.push(value);
				}
			}
		}
	}

	public static TrenchManager_original getInstance()
	{
		if (!instance)
		{
			instance = (TrenchManager_original)UnityEngine.Object.FindObjectOfType(typeof(TrenchManager_original));
			if (!instance)
			{
				UnityEngine.Debug.LogError("There needs to be one active TrenchManager_original script on a GameObject in your scene.");
			}
		}
		return instance;
	}

	public void Main()
	{
	}
}
