using System;

using UnityEngine;

public class CameraManager : MonoBehaviour
{
    [Header("Suggested settings: smooth=0.2")]
    [SerializeField] [Range(0.1f, 1f)] private float firstPersonSmoothness;
    [SerializeField] private Transform lookAt;
    [SerializeField] private Unity.Cinemachine.CinemachineVirtualCamera thirdPersonCamera;
    [SerializeField] private LayerMask firstPersonMask;
    [SerializeField] private LayerMask thirdPersonMask;
    [SerializeField] private float renderDistance;
    
    private float xSensitivity;
    private float ySensitivity;
    private float xRotation;
    private float yRotation;
    private bool firstPerson;
    private Unity.Cinemachine.CinemachineBrain cinemachineBrain;
    private new Camera camera;
    private GameManager gameManager;

    void Start()
    {
        thirdPersonCamera.GetCinemachineComponent<Unity.Cinemachine.CinemachinePOV>().m_VerticalAxis.Value = 15;
        thirdPersonCamera.GetCinemachineComponent<Unity.Cinemachine.CinemachinePOV>().m_HorizontalAxis.Value = -70;

        firstPerson = false;
        cinemachineBrain = GetComponent<Unity.Cinemachine.CinemachineBrain>();
        camera = GetComponent<Camera>();
        gameManager = FindObjectOfType<GameManager>();

        SetSensitivity(PlayerPrefs.GetFloat("sensitivity"));

        // set render distances
        float[] distances = new float[32];
        for (int i = 0; i < 12; i++)
        {
            if (i != 7)             // wall layer
                distances[i] = renderDistance;
            if (i == 11)             // wall layer
                distances[i] = 100;
        }
        camera.layerCullDistances = distances;
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetButtonDown("Camera") && !gameManager.gameIsPaused)
        {
            if(firstPerson)
            {
                cinemachineBrain.enabled = true;
                transform.position = transform.position + transform.up * 2f;
                camera.cullingMask = thirdPersonMask;
                firstPerson = false;
            }
            else
            {
                cinemachineBrain.enabled = false;
                camera.cullingMask = firstPersonMask;
                firstPerson = true;
            }
        }

        if(firstPerson)
        {
            float mouseX = Input.GetAxis("Mouse X") * Time.deltaTime * xSensitivity;
            float mouseY = Input.GetAxis("Mouse Y") * Time.deltaTime * ySensitivity;

            yRotation += mouseX;
            xRotation -= mouseY;
            xRotation = Mathf.Clamp(xRotation, -90f, 90f);

            transform.SetPositionAndRotation(Vector3.Lerp(transform.position, lookAt.position, firstPersonSmoothness), 
                                            Quaternion.Euler(xRotation, yRotation, 0));

            lookAt.rotation = Quaternion.Euler(0, yRotation, 0);

            // change position also to third person camera
            thirdPersonCamera.gameObject.transform.position = transform.position;
        }
    }

    public void SetSensitivity(float sensitivity)
    {
        xSensitivity = sensitivity * 20;
        ySensitivity = sensitivity * 20;

        thirdPersonCamera.GetCinemachineComponent<Unity.Cinemachine.CinemachinePOV>().m_VerticalAxis.m_MaxSpeed = sensitivity * 2 / 5;
        thirdPersonCamera.GetCinemachineComponent<Unity.Cinemachine.CinemachinePOV>().m_HorizontalAxis.m_MaxSpeed = sensitivity * 1.7f / 5;
    }
}
