using System.Collections;
using UnityEngine;

public class FPSGuns : MonoBehaviour
{
    [Header("References")]
    public Camera cam;                 // drag your child Camera here
    public Transform weaponRoot;       // WeaponRoot under the Camera
    public GameObject assaultRifle;    // rifle object (cube/model)
    public Transform rifleADS;         // child empty "ADS_Pos" under rifle
    public GameObject shotgun;         // shotgun object (cube/model)
    public Transform shotgunADS;       // child empty "ADS_Pos" under shotgun

    [Header("Rifle Stats")]
    public float rifleRange = 120f;
    public float rifleDamage = 20f;
    public float rifleFireRate = 0.12f;   // ~8 shots / sec
    public float rifleHipSpread = 0.01f;
    public float rifleADSSpread = 0.002f;

    [Header("Shotgun Stats")]
    public float shotgunRange = 22f;
    public float shotgunDamage = 12f;     // per pellet
    public int shotgunPellets = 7;
    public float shotgunHipSpread = 0.06f;
    public float shotgunADSSpread = 0.03f;
    public float shotgunFireRate = 0.8f;

    [Header("General")]
    public LayerMask hitMask;             // include Default (and Enemy if you use one)
    public float hipFOV = 70f;
    public float aimFOV = 50f;
    public float aimLerp = 12f;

    [Header("VFX")]
    public GameObject hitEffectPrefab;    // tiny sphere/particle with AutoDestroy
    public LineRenderer tracerPrefab;     // line renderer prefab with 2 points
    public float tracerLife = 0.05f;      // seconds

    private int weaponIndex = 0;          // 0 = rifle, 1 = shotgun
    private float nextFire = 0f;
    private bool aiming = false;

    private Vector3 rifleStartLocalPos;
    private Vector3 shotgunStartLocalPos;

    void Start()
    {
        if (!cam) cam = GetComponentInChildren<Camera>();

        if (assaultRifle) rifleStartLocalPos = assaultRifle.transform.localPosition;
        if (shotgun) shotgunStartLocalPos = shotgun.transform.localPosition;

        SelectWeapon(0);
        if (cam) cam.fieldOfView = hipFOV;
    }

    void Update()
    {
        // weapon swap
        if (Input.GetKeyDown(KeyCode.Alpha1)) SelectWeapon(0);
        if (Input.GetKeyDown(KeyCode.Alpha2)) SelectWeapon(1);

        // aim (RMB)
        aiming = Input.GetMouseButton(1);

        // fire (LMB)
        if (Input.GetButton("Fire1") && Time.time >= nextFire)
        {
            if (weaponIndex == 0)
            {
                nextFire = Time.time + rifleFireRate;
                ShootRifle();
            }
            else
            {
                nextFire = Time.time + shotgunFireRate;
                ShootShotgun();
            }
        }

        // FOV & slide weapon to ADS
        if (cam)
            cam.fieldOfView = Mathf.Lerp(cam.fieldOfView, aiming ? aimFOV : hipFOV, Time.deltaTime * aimLerp);

        if (weaponIndex == 0 && assaultRifle)
        {
            Vector3 t = aiming ? rifleADS.localPosition : rifleStartLocalPos;
            assaultRifle.transform.localPosition = Vector3.Lerp(
                assaultRifle.transform.localPosition, t, Time.deltaTime * aimLerp);
        }
        else if (weaponIndex == 1 && shotgun)
        {
            Vector3 t = aiming ? shotgunADS.localPosition : shotgunStartLocalPos;
            shotgun.transform.localPosition = Vector3.Lerp(
                shotgun.transform.localPosition, t, Time.deltaTime * aimLerp);
        }
    }

    void SelectWeapon(int index)
    {
        weaponIndex = index;
        if (assaultRifle) assaultRifle.SetActive(index == 0);
        if (shotgun) shotgun.SetActive(index == 1);
    }

    void ShootRifle()
    {
        float spread = aiming ? rifleADSSpread : rifleHipSpread;

        Vector3 dir = cam.transform.forward;
        dir += cam.transform.right * Random.Range(-spread, spread);
        dir += cam.transform.up * Random.Range(-spread, spread);
        dir.Normalize();

        // Debug ray (shows in Scene view while playing)
        Debug.DrawRay(cam.transform.position, dir * rifleRange, Color.red, 0.1f);

        if (Physics.Raycast(cam.transform.position, dir, out RaycastHit hit, rifleRange, hitMask))
        {
            // apply damage if target has EnemyHealth
            EnemyHealth hp = hit.collider.GetComponent<EnemyHealth>();
            if (hp) hp.TakeDamage(rifleDamage);

            // VFX
            SpawnHitEffect(hit.point, hit.normal);
            StartCoroutine(SpawnTracer(cam.transform.position, hit.point));
        }
        else
        {
            // tracer to max range
            StartCoroutine(SpawnTracer(cam.transform.position,
                cam.transform.position + dir * rifleRange));
        }
    }

    void ShootShotgun()
    {
        float spread = aiming ? shotgunADSSpread : shotgunHipSpread;

        for (int i = 0; i < shotgunPellets; i++)
        {
            Vector3 dir = cam.transform.forward;
            dir += cam.transform.right * Random.Range(-spread, spread);
            dir += cam.transform.up * Random.Range(-spread, spread);
            dir.Normalize();

            Debug.DrawRay(cam.transform.position, dir * shotgunRange, Color.yellow, 0.1f);

            if (Physics.Raycast(cam.transform.position, dir, out RaycastHit hit, shotgunRange, hitMask))
            {
                EnemyHealth hp = hit.collider.GetComponent<EnemyHealth>();
                if (hp) hp.TakeDamage(shotgunDamage);

                SpawnHitEffect(hit.point, hit.normal);
                StartCoroutine(SpawnTracer(cam.transform.position, hit.point));
            }
            else
            {
                StartCoroutine(SpawnTracer(cam.transform.position,
                    cam.transform.position + dir * shotgunRange));
            }
        }
    }

    void SpawnHitEffect(Vector3 pos, Vector3 normal)
    {
        if (!hitEffectPrefab) return;
        Instantiate(hitEffectPrefab, pos, Quaternion.LookRotation(normal));
    }

    IEnumerator SpawnTracer(Vector3 start, Vector3 end)
    {
        if (!tracerPrefab) yield break;
        LineRenderer lr = Instantiate(tracerPrefab);
        lr.positionCount = 2;
        lr.SetPosition(0, start);
        lr.SetPosition(1, end);
        yield return new WaitForSeconds(tracerLife);
        if (lr) Destroy(lr.gameObject);
    }
}
