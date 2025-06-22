using System;
using Features.DeathRecap.Scripts.Data.MockData;
using Features.DeathRecap.Scripts.Data.UiModel;
using TMPro;
using UnityEngine;

namespace Features.DeathRecap.Scripts
{
    public class DeathRecapGui : MonoBehaviour
    {
        [SerializeField]
        private TMP_Text totalDamageLabel;
        
        [SerializeField]
        private TMP_Text totalCrowdControlDurationLabel;
        
        [SerializeField]
        private TMP_Text totalHealingLabel;
        
        [SerializeField]
        private DamageBreakdownTab damageBreakdownTab;
        [SerializeField]
        private ControlTimelineTab controlTimelineTab;
        [SerializeField]
        private CombatLogTab combatLogTab;
        
        private DeathRecapUiModel model;

        private void Start()
        {
            this.gameObject.SetActive(false);
        }

        public void Show(DeathData_SO deathDataProvider)
        {
            this.model = new DeathRecapUiModel(deathDataProvider.deathData);
            
            this.totalDamageLabel.text = String.Format("<b>{0:0,0}</b> Total Damage", this.model.TotalDamage);
            this.totalCrowdControlDurationLabel.text = String.Format("<b>{0:0.##}</b> Total CC", this.model.TotalCrowdControlDurationSeconds);
            this.totalHealingLabel.text = String.Format("<b>{0:0,0}</b> Total Healing", this.model.TotalHealing);
            
            this.damageBreakdownTab.Init(this.model);
            this.controlTimelineTab.Init(this.model.CrowdControlEvents, this.model.CombatActions, this.model.HighestActorTotalDamage);
            this.combatLogTab.Init(this.model.CombatActions);

            this.ActivateTab1DamageBreakdown();
            this.gameObject.SetActive(true);
        }

        public void Close()
        {
            this.gameObject.SetActive(false);
        }

        public void ActivateTab1DamageBreakdown()
        {
            this.damageBreakdownTab.gameObject.SetActive(true);
            this.controlTimelineTab.gameObject.SetActive(false);
            this.combatLogTab.gameObject.SetActive(false);
        }

        public void ActivateTab2ControlTimeline()
        {
            this.damageBreakdownTab.gameObject.SetActive(false);
            this.controlTimelineTab.gameObject.SetActive(true);
            this.combatLogTab.gameObject.SetActive(false);
        }

        public void ActivateTab3CombatLog()
        {
            this.damageBreakdownTab.gameObject.SetActive(false);
            this.controlTimelineTab.gameObject.SetActive(false);
            this.combatLogTab.gameObject.SetActive(true);
        }
    }
}
