using UnityEngine;

public class Link : MonoBehaviour
{
    private GameObject _jnt1, _jnt2;

    public void Initialise(GameObject jnt1, GameObject jnt2)
    {
        _jnt1 = jnt1;
        _jnt2 = jnt2;

        Adjust();
    }

    // Update is called once per frame
    void Update()
    {
        Adjust();
    }

    private void Adjust()
    {
        Vector3 pos1 = _jnt1.transform.position, pos2 = _jnt2.transform.position;
        Vector3 scl = transform.localScale;
        Vector3 dir = pos2 - pos1;

        transform.position = pos1 + dir * 0.5f;
        transform.rotation = Quaternion.LookRotation(dir.normalized);
        transform.localScale = new(scl.x, scl.y, dir.magnitude);
    }
}
