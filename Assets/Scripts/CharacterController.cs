using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class MyCharacterController : MonoBehaviour
{
    //public enum currentWeapon
    //{
    //    Deagle,
    //    Ak47
    //}   


    public static MyCharacterController Instance { get; private set; }

    public Camera cam;

    public Transform cameraTransform;
    public Transform playerBodyDeagle;
    public Transform playerBodyAk47;
    public Transform currentPlayerBody;

    private Vector3 currentRotationForRecoil;
    private Vector3 targetRotationForRecoil;
    public bool recoilBool = false; 

    public float mouseSensitivity = 100f;
    private float xRotation = 0f;
    private float yRotation = 0f;
    public float walkSpeed = 5f;
    public float crouchSpeed = 2f;
    public float jumpForce = 5f;
    public float gravity;
    private Vector3 velocity;
    private bool isGrounded;
    public Transform groundCheck;
    public float groundDistance;
    public LayerMask groundMask;
    private bool isCrouching = false;
    private float originalHeight;
    public float crouchHeight = 1f;
    private UnityEngine.CharacterController controller;
    public Transform handPivot;

    public Animator currentAnimator;

    public float range = 100f;
    public float damage = 10f;
    public LayerMask targetLayer;
    public GameObject bulletPrefab; 
    public Transform firePoint;

    public bool triggerChanged;

    public GameObject deagleObject;
    public GameObject akObject;
    public GameObject activeWeaponObject;
    public AbsWeapon activeWeapon
    {
        get
        {
            return activeWeaponObject.GetComponent<AbsWeapon>();
        }
    }

    Quaternion originalRotation;

    public GameObject hitVFX;
    private void Awake()
    {
        if (Instance != null && Instance != this) Destroy(this.gameObject);
        Instance = this;
    }


    void Start()
    {
        
        Cursor.lockState = CursorLockMode.Locked;
        controller = GetComponent<UnityEngine.CharacterController>();
        originalHeight = controller.height;
        groundDistance = 1f;
        gravity = -40f;
        currentPlayerBody = playerBodyDeagle;
        activeWeaponObject = deagleObject;
        currentAnimator = deagleObject.GetComponent<Animator>();
        currentAnimator.SetTrigger("IdleTrigger");

        triggerChanged = false;
        UI_Manager.Instance.UpdateAmmo(10,10);

        originalRotation = transform.localRotation;


    }

    void Update()
    {
        



        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;
        xRotation += mouseY;
        yRotation += mouseX;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);
        
        isGrounded = Physics.CheckSphere(groundCheck.position, groundDistance, groundMask);

        if (isGrounded && velocity.y < 0) {
            velocity.y = -2f;
        }
        Debug.Log("isGrounded:" + isGrounded);

        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");
        float speed = isCrouching ? crouchSpeed : walkSpeed;
        Vector3 forward = handPivot.forward;
        forward.y = 0f;
        forward.Normalize();
        Vector3 right = handPivot.right;
        right.y = 0f;
        right.Normalize();
        Vector3 move = right * x + forward * z;
        controller.Move(speed * Time.deltaTime * -move);
        if( (x != 0 || z != 0) && activeWeapon.IsAvaible) { currentAnimator.ResetTrigger("IdleTrigger"); currentAnimator.SetTrigger("WalkTrigger"); triggerChanged = true; }
        else if( x == 0 && z == 0 && triggerChanged && activeWeapon.IsAvaible) { currentAnimator.SetTrigger("IdleTrigger"); currentAnimator.ResetTrigger("WalkTrigger"); }


        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpForce * -2f * gravity);
        }
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);

        if (Input.GetKeyDown(KeyCode.LeftControl)) {
            controller.height = crouchHeight;
            isCrouching = true;
        }

        if (Input.GetKeyUp(KeyCode.LeftControl)) {
            controller.height = originalHeight;
            isCrouching = false;
        }

        if (Input.GetKeyDown(KeyCode.Q))
        {
            if (!activeWeapon.IsAvaible) { Debug.Log("Uygun deðil."); }
            else if (activeWeapon.IsReloading) { 
                activeWeapon.IsAvaible = true;
                activeWeapon.IsReloading = false;
                UI_Manager.Instance.ammoFillImageObject.SetActive(false);
                activeWeapon.StopCoroutine(activeWeapon.reloadCoroutine);
                StartCoroutine(SwitchWeaponCoroutine());
            }

            else { StartCoroutine(SwitchWeaponCoroutine()); }

            

        }

        if (Input.GetKeyDown(KeyCode.R))
        {
            activeWeapon.Reload();
        }

        if (activeWeapon is Deagle)
        {
            if (Input.GetMouseButtonDown(0)) //
            {
                Debug.Log("Ateþ Edildi");
                activeWeapon.TryFireSingle();            
            }
        }
        else if (activeWeapon is AK47)
        {
            if (Input.GetMouseButtonDown(0))
            {
                activeWeapon.StartFiring();

            }
            if (Input.GetMouseButtonUp(0))
            {
                activeWeapon.StopFiring();
            }
        }


        targetRotationForRecoil = Vector3.Lerp(targetRotationForRecoil, Vector3.zero, activeWeapon.RecoilRecoverySpeed * Time.deltaTime);
        currentRotationForRecoil = Vector3.Slerp(currentRotationForRecoil, targetRotationForRecoil, activeWeapon.RecoilSnappiness * Time.deltaTime);
        cameraTransform.localRotation = Quaternion.Euler(xRotation, yRotation, 0f) * Quaternion.Euler(currentRotationForRecoil);
        currentPlayerBody.localRotation = Quaternion.Euler(xRotation, yRotation, 0f) * Quaternion.Euler(currentRotationForRecoil);

    }

    IEnumerator SwitchWeaponCoroutine()
    {

        Vector3 start = handPivot.position;
        Vector3 targetPosition = new Vector3(start.x, start.y - 3f, start.z);
        float timer = 0f;

        while (timer < 0.3f)
        {
            timer += Time.deltaTime;
            handPivot.position = Vector3.Lerp(new Vector3(this.transform.position.x, this.transform.position.y, this.transform.position.z),
                new Vector3(this.transform.position.x, this.transform.position.y-3, this.transform.position.z), timer / 0.3f);

            yield return null;
        }


        SwitchWeapon();
        activeWeapon.IsAvaible = false;

        timer = 0f;

        while (timer < 0.3f)
        {
            Debug.Log("Geri Geliyor");
            timer += Time.deltaTime;
            handPivot.position = Vector3.Lerp(new Vector3(this.transform.position.x, this.transform.position.y - 3, this.transform.position.z),
                new Vector3(this.transform.position.x, this.transform.position.y, this.transform.position.z),  timer / 0.3f);
            yield return null;
        }

        handPivot.position = this.transform.position;
        activeWeapon.IsAvaible = true;
    }


    public void SwitchWeapon()
    {
        //activeWeaponObject.Stop();

        if (activeWeaponObject == deagleObject)
        {
            akObject.SetActive(true);
            deagleObject.SetActive(false);
            Debug.Log($"Aktif Silah: {activeWeaponObject.name}");
            activeWeaponObject = akObject;
            currentAnimator = activeWeaponObject.GetComponent<Animator>();
            currentAnimator.SetTrigger("IdleTrigger");
            triggerChanged = false;
            firePoint = activeWeapon.GetComponent<AbsWeapon>().firePointWeapon;
        }
        else
        {
            akObject.SetActive(false); 
            deagleObject.SetActive(true);
            Debug.Log($"Aktif Silah: {activeWeaponObject.name}");
            activeWeaponObject = deagleObject;
            currentAnimator = activeWeaponObject.GetComponent<Animator>();
            currentAnimator.SetTrigger("IdleTrigger");
            triggerChanged = false;
            firePoint = activeWeapon.GetComponent<AbsWeapon>().firePointWeapon;
        }

        UI_Manager.Instance.ChangeSelector();
        UI_Manager.Instance.UpdateAmmo(activeWeapon.currentAmmo, activeWeapon.MaxAmmo);

    }


    void OnGUI()
    {
        float posX = (Screen.width - 15) / 2;
        float posY = (Screen.height - 15) / 2;
        GUI.Box(new Rect(posX, posY, 15, 15), "");
    }

    public void Shoot(float damage)
    {
        currentAnimator.ResetTrigger("IdleTrigger");
        currentAnimator.ResetTrigger("WalkTrigger");
        currentAnimator.SetTrigger("ShootTrigger");

        AnimatorClipInfo[] clipInfo = currentAnimator.GetCurrentAnimatorClipInfo(0);
        float clipLength = clipInfo[0].clip.length;
        Debug.Log("Animasyon Süresi: " + clipLength + " saniye");


        Ray ray = cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, range, targetLayer))
        {
            Debug.Log("Vurdu: " + hit.collider.name);

            Enemy hp = hit.collider.GetComponent<Enemy>();

            if (hp != null)
            {
                hp.TakeDamage(damage);
                Debug.Log("Hedefin kalan saðlýðý: " + hp.GetComponent<Health>().hp);
            }

            ShowProjectile(hit.point);
        }
        else
        {
            ShowProjectile(ray.GetPoint(range));
        }

        ShootRecoil();



    }

    void ShootRecoil()
    {
        float xRecoil = Random.Range(-activeWeapon.HorizontalRecoil, activeWeapon.HorizontalRecoil);
        float yRecoil = activeWeapon.VerticalRecoil;
        targetRotationForRecoil += new Vector3(-yRecoil, xRecoil, 0);
    }

    void ShowProjectile(Vector3 target)
    {
        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, Quaternion.identity);
        StartCoroutine(MoveBullet(bullet, target));
    }

    IEnumerator MoveBullet(GameObject bullet, Vector3 target)
    {
        float t = 0;
        Vector3 start = bullet.transform.position;
        while (t < 1)
        {
            t += Time.deltaTime * 10; 
            bullet.transform.position = Vector3.Lerp(start, target, t);
            yield return null;
        }



        GameObject vfx = Instantiate(hitVFX, bullet.transform.position, Quaternion.identity);
        Destroy(vfx, 3f);
        Destroy(bullet);
    }

    
}
