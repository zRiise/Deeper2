using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Grapple : MonoBehaviour
{
    [SerializeField] LayerMask cubeLayer;
	private LineRenderer aimingLine;
    
    // Start is called before the first frame update
    void Start()
    {
        aimingLine = GetComponent<LineRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        Aim();
    }

    private void Aim() {
		//aimingLine.SetPosition(0, transform.position);
		Ray aimingRay = Camera.main.ScreenPointToRay(Input.mousePosition);
		if (Physics.Raycast(aimingRay, out RaycastHit aimHit, 100f, cubeLayer)) {
			//aimingLine.SetPosition(1, aimHit.point);
            Debug.DrawRay(aimingRay.origin, aimingRay.direction, Color.blue);
		}
	}
}
