using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    #region Variables & Initialization 
    //  ---------------------------------
    //  main parameters
	[SerializeField] Transform cam;

    [SerializeField] float rotSpeed = 100;

    [SerializeField] float moveSpeed = 7.0f;
    [SerializeField] float maxSpeed = 20.0f;
    [SerializeField] float acceleration = 10.0f;
    [SerializeField] float airAcceleration = 1.0f;
    [SerializeField] float friction = 6.0f;
    [SerializeField] float jumpSpeed = 8.0f;
	[SerializeField] float rampAngle = 45;

    float realMaxSpeed, realMoveSpeed, realAirAccel; //  current speed being the actual movespeed post-speed mults
    Vector2 rotation;
    Vector3 playerVelocity;
    //  ---------------------------------

	Rigidbody controller;

	[SerializeField] bool grounded;

    float jumpBuffer = 0;
	float jumpTime = 0;

    private void OnEnable()
    {
		controller = GetComponent<Rigidbody> ();
        realMaxSpeed = maxSpeed;
        realMoveSpeed = moveSpeed; 
        realAirAccel = airAcceleration;

        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
		Debug.Log ("PlayerMovement-OnEnable");
    }
    #endregion

    #region Movement Setup
    private void Update()
    {
		//  Ground slope
		RaycastHit hitInfo;

		var ray = new Ray(transform.position + (Vector3.up * 0.25f), Vector3.down);
		grounded = Physics.SphereCast(ray, 0.199f, out hitInfo, 0.45f);

		if (jumpTime > 0)
			jumpTime -= Time.deltaTime;

        //  Rotation
		PlayerRotation();

        //  Movement Input
        var inputVector = MovementInput();
        inputVector = Vector2.ClampMagnitude(inputVector, 1f);

        Vector3 wishdir = transform.right * inputVector.x + transform.forward * inputVector.y;

        //  Jump input
        jumpBuffer -= Time.deltaTime;

		if (Input.GetButtonDown("Jump"))
            jumpBuffer = 0.05f;

        //  Crouching
        /*var isCrouching = input.actions["Crouch"].IsPressed() & realMoveSpeed > 0;

        var standHeight = isCrouching ? 0.6f : 1.75f;  //  Was: 0.3, 1
        AdjustHeight(standHeight);

        if (realMoveSpeed <= 0) {
            SetSpeedMultiplier("Crouching");
        }
        else {  //  Don't allow crouching while frozen
            if (input.actions["Crouch"].WasPressedThisFrame())
                SetSpeedMultiplier("Crouching", 0.6f);
            if (input.actions["Crouch"].WasReleasedThisFrame())
                SetSpeedMultiplier("Crouching");
        }*/

        //var boosting = false;

        //  Movement
        if (grounded)
        {
            //jumpReset = false;
            GroundedMovement(wishdir, hitInfo);
        }
        else
        {
            AirMovement(wishdir, hitInfo);
        }

        //  Gravity
        var steep = IsSteep(hitInfo);
        playerVelocity += (steep ? SteepAdustedVelocity(hitInfo) : Physics.gravity * Time.deltaTime);

		//controller.AddForce(playerVelocity * Time.deltaTime, ForceMode.VelocityChange);
		var gravity = controller.velocity.y;
		var clampedVel = Vector3.ClampMagnitude (controller.velocity, maxSpeed);
		var combinedVel = new Vector3(clampedVel.x, gravity, clampedVel.z);
		//controller.velocity = combinedVel;
		controller.velocity = playerVelocity;
    }


    Vector3 MovementInput()
    {
		var inputX = Input.GetAxis("Horizontal");
		var inputY = Input.GetAxis("Vertical");

        return new Vector2(inputX, inputY);
    }
    #endregion

    #region Quake Movement
    //  ---------------------------------
    //  QUAKE MOVEMENT
    private void GroundedMovement(Vector3 wishDir, RaycastHit hitInfo)
    {
        var steep = IsSteep(hitInfo);

        //  Friction
        var speed = playerVelocity.magnitude;
        if (speed != 0) {
            var drop = speed * friction * Time.deltaTime;
            playerVelocity *= Mathf.Max(speed - drop, 0) / speed;
        }

        if (steep)
            playerVelocity += SteepAdustedVelocity(hitInfo);
        
        Accelerate(wishDir, acceleration, realMoveSpeed, hitInfo);   //  Accelerate

        //  Jump
        if (jumpBuffer > 0 & !steep & realMoveSpeed > 0)
        {
            jumpBuffer = 0;
            playerVelocity.y = jumpSpeed;
			grounded = false;
			jumpTime = 0.15f;
        }
    }

    private void AirMovement(Vector3 wishDir, RaycastHit hitInfo)
    {
        Accelerate(wishDir, realAirAccel, realMaxSpeed / 2, hitInfo);
    }

    void Accelerate(Vector3 wishdir, float accel, float maxVel, RaycastHit hitInfo)
    {
        var steep = IsSteep(hitInfo);

        var currentSpeed = Vector3.Dot(playerVelocity, wishdir);
        var addSpeed = maxVel - currentSpeed;

        if (addSpeed <= 0)
            return;

        float accelSpeed = accel * Time.deltaTime * maxVel;
        if (accelSpeed > addSpeed)
            accelSpeed = addSpeed;

        var slopeVel = SlopeAdjustedVelocity(wishdir, hitInfo);
        var steepVel = steep ? SteepAdustedVelocity(hitInfo) : slopeVel;

        var dot = Vector3.Dot(slopeVel, steepVel);
        dot = dot < 0 ? -dot : 1; 

        wishdir = slopeVel * dot;

        playerVelocity += accelSpeed * wishdir;
    }
    //  ---------------------------------
    #endregion

    #region Movement Functions
    //  prevents 'bumping' when walking downhill
    Vector3 SlopeAdjustedVelocity(Vector3 vel, RaycastHit hitInfo)
    {
        if (hitInfo.point != Vector3.zero)
        {
			return Vector3.ProjectOnPlane (vel, hitInfo.normal);
            /*var slopeRotation = Quaternion.FromToRotation(Vector3.up, hitInfo.normal);
            var adjustedVel = slopeRotation * vel;

            //  check is slope
            if (adjustedVel.y < 0)
                return adjustedVel;*/
        }

        return vel;
    }

    Vector3 SteepAdustedVelocity(RaycastHit hitInfo)
    {
        //  sliding
        Vector3 globalDown = Vector3.down;
        Vector3 normal = hitInfo.normal;

        var slideDir = Vector3.ProjectOnPlane(globalDown, normal).normalized * -Physics.gravity.y * Time.deltaTime * 2;

        return slideDir;  //  speed
    }

    bool IsSteep(RaycastHit hitInfo)
    {
        if(hitInfo.point == Vector3.zero)
            return false;

        var normal = hitInfo.normal;
        float angle = Vector3.Angle(Vector3.up, normal);

		return angle > rampAngle;
    }

    public void PlayerRotation()
    {
        Vector2 rotAxis;
        //  handle input
        rotAxis = new Vector2(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y")) * Time.deltaTime;

        //  Vertical look
        rotation.x -= rotAxis.y * rotSpeed * 3;
        rotation.x = Mathf.Clamp(rotation.x, -80f, 80f);

        cam.transform.localEulerAngles = Vector3.right * rotation.x;

        //  Horizontal look
        rotation.y += rotAxis.x * rotSpeed * 3;
        transform.localEulerAngles = Vector3.up * rotation.y;
    }
		
    #endregion

    #region Helper Functions
    //  ---------------------------------
    //  helper functions

    void UpdateSpeed()
    {
        var multiplier = 1f;

        realMoveSpeed = moveSpeed;
        realMaxSpeed = maxSpeed;

        realMoveSpeed *= multiplier;
        realMaxSpeed *= multiplier;
    }

    public void ResetCamOffset()
    {
        rotation.x = cam.transform.localEulerAngles.x;
        rotation.y = transform.localEulerAngles.y;
    }

    //  ---------------------------------
    #endregion
}
