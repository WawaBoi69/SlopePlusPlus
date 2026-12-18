using UnityEngine;

public class Prefabs : MonoBehaviour
{
	public static Prefabs instance;

	public GameObject SpawnPos;

	public GameObject buildings;

	public GameObject dropTunnel;

	public GameObject tunnelArcLong;

	public GameObject tunnelArcLongDanger;

	public GameObject slope;

	public GameObject slopeSpeedArrows;

	public GameObject thin;

	public GameObject dogleg;

	public GameObject speedUp;

	public GameObject speedUpNoSpawn;

	public GameObject thinNoJump;

	public GameObject obsticleThin;

	public GameObject deathTower;

	public GameObject obsticleLeft;

	public GameObject obsticleLeftRight;

	public GameObject obsticleMiddle;

	public GameObject updown1;

	public GameObject updown2;

	public GameObject updown3;

	public GameObject mover;

	public GameObject slopeWideTiltLeft;

	public GameObject slopeWideTiltRight;

	public GameObject tunnelArc;

	public GameObject tunnelArcDanger;

	public GameObject tunnel;

	public GameObject tunnelRoof;

	public GameObject jump;

	public GameObject jumpGapMid;

	public GameObject score;

	public GameObject tCloseCam;

	public GameObject MSlopeThree;

	public GameObject MLeftSlant;

	public GameObject MRightSlant;

	public GameObject MSpeedTunnel;

	public GameObject MDeathTunnel;

	public GameObject MTreblock;

	public GameObject MHor;

	public GameObject MVert;

	public GameObject SLeftSlant;

	public GameObject SRightSlant;

	public GameObject SplitSlope;

	private void Awake()
	{
		instance = this;
	}
}
