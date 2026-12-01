using UnityEngine;

public class Score : MonoBehaviour
{
    private int _score;

    [SerializeField]
    private ModuleCommunication _moduleCommunication;

    private void OnEnable()
    {
        _moduleCommunication.OnSpaceInput.AddListener(AddScore);
    }

    private void OnDisable()
    {
        _moduleCommunication.OnSpaceInput.RemoveListener(AddScore);
    }



    public void AddScore(int nilai)
    {

        _score += nilai;
      
    }


   


}
