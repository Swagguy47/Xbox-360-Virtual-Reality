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

    float realMaxSpeed, realMoveSpeed, realAirAccel; //  current speed being the actual movespeed post-speed mults
    Vector2 rotation;
    Vector3 playerVelocity;
    //  ---------------------------------

    //CharacterController controller => GetComponent<CharacterController>();
	Rigidbody controller;
    //PlayerInput input => GetComponent<PlayerInput>();

    //  values that'll be multiplied to top move speed 
    //  mostly for slowing player w/ support for multiple slowing sources
    //Dictionary<string, float> speedMults = new(); 
    
    //  if rotationOverride > 0 rotation input is ignored
    //  basic multi source support, ++ when freezing and -- when unfreezing
    //List<string> rotationOverride = new();

	[SerializeField] bool grounded;

    float jumpBuffer = 0;
	float jumpTime = 0;
    //  jumpReset for knowing if jump key released in air so boost can initiate
    //bool jumpReset, boosting;

    //  save info
    //string rotationKey = "pla_rotation", velocityKey = "pla_velocity";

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
		//	TODO: REIMPLIMENT CUSTOM GROUNDED CHECK
        //grounded = controller.isGrounded;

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

            //  Boost setup
            /*if (!jumpReset & !input.actions["Jump"].IsPressed())
                jumpReset = true;

            if (input.actions["Jump"].IsPressed() & jumpReset & realBoostFuel != 0 & boostCool <= 0)
                boosting = true;*/
        }

        //AirBoost(boosting);

        //  Gravity
        var steep = IsSteep(hitInfo);
        playerVelocity += (steep ? SteepAdustedVelocity(hitInfo) : Physics.gravity * Time.deltaTime);

        //playerVelocity.y += Physics.gravity.y * Time.deltaTime;

		controller.AddForce(playerVelocity * Time.deltaTime, ForceMode.VelocityChange);
		var gravity = controller.velocity.y;
		var clampedVel = Vector3.ClampMagnitude (controller.velocity, maxSpeed);
		var combinedVel = new Vector3(clampedVel.x, gravity, clampedVel.z);
		controller.velocity = combinedVel;
    }

    /*void AirBoost(bool boosting)
    {
        if (boosting) {
            //  Decel
            if (playerVelocity.y < -1)
                playerVelocity.y += (15f * Time.deltaTime);

            playerVelocity.y += (boostSpeed * Time.deltaTime);
            realBoostFuel -= Time.deltaTime;

            //  Air accel
            realAirAccel = airAcceleration * 3.5f;
        }
        else {
            //  Fuel regen
            realBoostFuel += Time.deltaTime / 1.75f;
            realAirAccel = airAcceleration;
        }

        realBoostFuel = Mathf.Clamp(realBoostFuel, 0, boostFuel);

        //  Cooldown
        if (realBoostFuel == 0) {
            jumpReset = false;
            boostCool = 1f;
        }

        if (boostCool > 0)
            boostCool -= Time.deltaTime;

        //Debug.Log($"realBoostFuel: {realBoostFuel} boostCool: {boostCool}");
    }*/

    /*private void AdjustHeight(float height)
    {
        float center = height / 2;

        controller.height = Mathf.LerpUnclamped(controller.height, height, 5 * Time.deltaTime);
        controller.center = Vector3.LerpUnclamped(controller.center, new Vector3(0, center, 0), 5 * Time.deltaTime);

        cam.transform.localPosition = new Vector3(0, controller.height / 1.16676f, 0);
    }*/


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
            
        /*else if (steep)
            playerVelocity.y = -1.0f;   //  Ground stick*/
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
            var slopeRotation = Quaternion.FromToRotation(Vector3.up, hitInfo.normal);
            var adjustedVel = slopeRotation * vel;

            //  check is slope
            if (adjustedVel.y < 0)
                return adjustedVel;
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

        return angle > 45;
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

        //  TODO: this rotation axis does not scale properly on lower fps
        //transform.Rotate(Vector3.up, rotAxis.x * (rotSpeed * 3));
    }

    //  prevents velocity buildup against surfaces
	/*private void OnCollisionEnter(Collision hit)
    {
        var wallVel = Vector3.Dot(playerVelocity, hit.normal);

        if (wallVel < 0)
            playerVelocity -= hit.normal * wallVel;
    }*/
    #endregion

    #region Helper Functions
    //  ---------------------------------
    //  helper functions
    /*public void SetSpeedMultiplier(string key, float value)
    {
        if (speedMults.ContainsKey(key)) {
            speedMults[key] = value;
            return;
        }
        speedMults.Add(key, value);

        UpdateSpeed();
    }

    public void SetSpeedMultiplier(string key)
    {
        if (speedMults.ContainsKey(key))
            speedMults.Remove(key);

        UpdateSpeed();
    }*/

    void UpdateSpeed()
    {
        var multiplier = 1f;

        realMoveSpeed = moveSpeed;
        realMaxSpeed = maxSpeed;

        //foreach (var val in speedMults.Values)
        //    multiplier *= val;

        realMoveSpeed *= multiplier;
        realMaxSpeed *= multiplier;
    }

    /*public void SetRotationOverride(string key, bool val)
    {
        if (val) {
            rotationOverride.Add(key);
            return;
        }

        if (rotationOverride.Contains(key))
            rotationOverride.Remove(key);

        if(rotationOverride.Count == 0)
            ResetCamOffset();
    }*/

    public void ResetCamOffset()
    {
        rotation.x = cam.transform.localEulerAngles.x;
        rotation.y = transform.localEulerAngles.y;
    }

    public string DebugInfo()
    {
        var info = "playerVelocity: " + playerVelocity.magnitude;
        info += "\nmoveSpeed: " + realMoveSpeed;
        info += "\nmaxSpeed: " + realMaxSpeed;
        info += "\nacceleration: " + acceleration;
        info += "\nairAcceleration: " + realAirAccel;
        info += "\n\nOVERRIDES:\n" + new string('-', 10);
        /*foreach (var moveOverride in speedMults)
            info += "\n(MOV) : " + moveOverride.Key + " | " + moveOverride.Value;
        info += "\n";
        foreach (var rotOverride in rotationOverride)
            info += "\n(ROT) : " + rotOverride;*/
        info += "\n" + new string('-', 10);

        return info;
    }
    //  ---------------------------------
    #endregion
}
