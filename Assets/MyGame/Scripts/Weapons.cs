using UnityEngine;
using TMPro;
using DG.Tweening;
using MilkShake;
using System;

public class Weapons : MonoBehaviour
{
    //Gun stats
    public float damage;
    public float timeBetweenShooting, spread, range, reloadTime, reloadRotateCount, timeBetweenShots;
    float SaveSpred;
    public int magazineSize, bulletsPerTap;
    public bool allowButtonHold;
    int bulletsLeft, bulletsShot;


    //bools 
    bool shooting, readyToShoot, reloading;


    //Reference
    public Camera fpsCam;
    public Transform attackPoint;
    public RaycastHit rayHit;
    public LayerMask whatIsEnemy;
    //Graphics
    public GameObject Sound, bulletHoleGraphic;
    public Shaker MyShaker;
    public ShakePreset MyShakePreset;
    public float camShakeMagnitude, camShakeDuration;
    public TextMeshProUGUI text;

    public Transform Gun;
    public AnimationCurve animationCurve;
    public float AnimForce, AnimSpeed;
    public float ZoomScale, ConstantZoom;
    public float ZoomUnspreadForce = 0.8f;
    float CurrentZoomScale, SaveZoom;
    private void Start()
    {
        SaveSpred = spread;
        CurrentZoomScale = ConstantZoom;
        SaveZoom = ConstantZoom;
        bulletsLeft = magazineSize;
        readyToShoot = true;
    }
    private void Update()
    {
        MyInput();

        fpsCam.fieldOfView = Mathf.Lerp(fpsCam.fieldOfView, CurrentZoomScale, Time.deltaTime * 5f);

        //SetText
        text.SetText(bulletsLeft + "/" + magazineSize);
    }
    private void MyInput()
    {
        if (allowButtonHold) shooting = Input.GetKey(KeyCode.Mouse0);
        else shooting = Input.GetKeyDown(KeyCode.Mouse0);

        if (Input.GetKeyDown(KeyCode.R) && bulletsLeft < magazineSize && !reloading) Reload();
        if (Input.GetMouseButtonDown(1)) Zoom();
        else if (Input.GetMouseButtonUp(1)) UnZoom();

        //Shoot
        if (readyToShoot && shooting && !reloading && bulletsLeft > 0){
            bulletsShot = bulletsPerTap;
            Shoot();
        }
    }
    private void Shoot()
    {
        readyToShoot = false;


        //Spread
        float x = UnityEngine.Random.Range(-spread, spread);
        float y = UnityEngine.Random.Range(-spread, spread);


        //Calculate Direction with Spread
        Vector3 direction = fpsCam.transform.forward + new Vector3(x, y, 0);


        //RayCast
        if (Physics.Raycast(fpsCam.transform.position, direction, out rayHit, range, whatIsEnemy))
        {
            Debug.Log(rayHit.collider.name);


            if (rayHit.collider.CompareTag("Enemy"))
                rayHit.collider.GetComponent<EnemyHp>().TakeDamage(damage);
        }


        //ShakeCamera
        MyShaker.Shake(MyShakePreset);


        //Graphics
        GameObject paint = Instantiate(bulletHoleGraphic, rayHit.point + rayHit.normal * 0.1f, Quaternion.identity);
        Quaternion baseRotation = Quaternion.LookRotation(rayHit.normal);
        Quaternion randomZRotation = Quaternion.AngleAxis(UnityEngine.Random.Range(0f, 360f), rayHit.normal);
        paint.transform.rotation = randomZRotation * baseRotation;

        paint.transform.SetParent(rayHit.transform);

        Sequence animation = DOTween.Sequence();
        animation
            .Append(Gun.DOLocalRotate(new Vector3(-AnimForce, 0, 0), AnimSpeed).SetEase(animationCurve))
            .Append(Gun.DOLocalRotate(Vector3.zero, AnimSpeed));
        Instantiate(Sound, transform.position, transform.rotation);


        bulletsLeft--;
        bulletsShot--;


        Invoke("ResetShot", timeBetweenShooting);


        if(bulletsShot > 0 && bulletsLeft > 0)
        Invoke("Shoot", timeBetweenShots);
    }
    private void ResetShot()
    {
        readyToShoot = true;
    }
    private void Reload()
    {
        reloading = true;
        Sequence animation = DOTween.Sequence();
        animation
            .Append(Gun.DOLocalRotate(Vector3.zero, AnimSpeed))
            .Append(Gun.DOLocalRotate(new Vector3(-360 * reloadRotateCount, 0, 0), reloadTime, RotateMode.FastBeyond360).SetEase(animationCurve))
            .Append(Gun.DOLocalRotate(Vector3.zero, AnimSpeed));
        Invoke("ReloadFinished", reloadTime);
    }
    private void ReloadFinished()
    {
        bulletsLeft = magazineSize;
        reloading = false;
    }
    private void Zoom()
    {
        SaveZoom = fpsCam.fieldOfView;
        CurrentZoomScale = ZoomScale;
        spread *= ZoomUnspreadForce;
    }
    private void UnZoom()
    {
        CurrentZoomScale = SaveZoom;
        spread = SaveSpred;
    }
}
