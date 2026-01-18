using UnityEngine;

public class Rubberband : MonoBehaviour
{
    [SerializeField] CharacterController2D _Player1;
    [SerializeField] CharacterController2D _Player2;
    [SerializeField] private Joint2D _EnableSpringJoint;
    [SerializeField] private float _MaxDistance;
    [SerializeField] private float _MinDistance;
    [SerializeField] private float _DistanceBetween;




    // Start is called before the first frame update
    void Start()
    {

        _EnableSpringJoint.enabled = false;
        
    }



    // Update is called once per frame
    void FixedUpdate()
    {
        // Check the distance between the players
        _DistanceBetween = Vector3.Distance(_Player1.transform.position, _Player2.transform.position);

        Spring();
    }



    public void Spring()
    {
        // Enable spring joint based on distance
        if (_DistanceBetween > _MaxDistance)
        {

            _EnableSpringJoint.enabled = true;

        }
        
        if (_DistanceBetween < _MinDistance)
        {

            _EnableSpringJoint.enabled = false;
        
        }
    }
}
