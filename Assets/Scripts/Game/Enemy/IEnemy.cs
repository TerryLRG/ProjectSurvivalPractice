namespace ProjectSurvival
{
    public interface IEnemy
    {
        void Hurt(float damageValue,bool force = false,bool critical = false);
        void SetSpeedScale(float hpScaleValue);
        void SetHpScale(float speedScaleValue);
    }
} 