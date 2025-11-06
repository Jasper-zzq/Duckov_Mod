using UnityEngine;
using System.Reflection;
using ItemStatsSystem;
using ItemStatsSystem.Items;
using System.Collections.Generic;

namespace DuckovTianyan
{
    public class ModBehaviour:Duckov.Modding.ModBehaviour
    {
        private bool tianyanEnabled = false;
        private bool hasModifiedItem848 = false; // 是否已经修改过ID#848装备
        
        // 存储原始视野角度
        private float originalViewAngle = 0f;
        private bool hasStoredOriginalValues = false;
        
        private void Awake()
        {
            // 在游戏初始化时修改ID#848装备的预制体
            ModifyItem848Prefab();
        }
        
        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.KeypadPlus))
            {
                ToggleTianyan();
            }
        }
        
        /// <summary>
        /// 修改ID#848装备的预制体属性
        /// </summary>
        private void ModifyItem848Prefab()
        {
            if (hasModifiedItem848) return;
            
            try
            {
                // 获取物品资产集合
                var itemCollection = ItemAssetsCollection.Instance;
                if (itemCollection == null)
                {
                    Debug.LogWarning("[天眼Mod] 无法获取ItemAssetsCollection实例");
                    return;
                }
                
                // 获取ID#848的物品预制体
                Item item848Prefab = ItemAssetsCollection.GetPrefab(848);
                if (item848Prefab == null)
                {
                    Debug.LogWarning("[天眼Mod] 无法找到ID#848的物品预制体");
                    return;
                }
                
                Debug.Log($"[天眼Mod] 找到装备: {item848Prefab.DisplayName} (ID: 848)");
                
                // 获取修饰符组件
                var modifierCollection = item848Prefab.Modifiers;
                if (modifierCollection == null)
                {
                    Debug.LogWarning("[天眼Mod] 装备ID#848没有Modifiers组件");
                    return;
                }
                
                // 查找并移除所有负面的ViewDistance修饰符
                var modifiersToRemove = new List<ModifierDescription>();
                foreach (var modifier in modifierCollection)
                {
                    if (modifier.Key == "ViewDistance")
                    {
                        // 检查是否为负面修饰符
                        bool isNegative = modifier.Value < 0;
                        bool isReducingPercentage = (modifier.Type == ItemStatsSystem.Stats.ModifierType.PercentageMultiply && modifier.Value < 1) ||
                                                   (modifier.Type == ItemStatsSystem.Stats.ModifierType.PercentageAdd && modifier.Value < 0);
                        
                        if (isNegative || isReducingPercentage)
                        {
                            modifiersToRemove.Add(modifier);
                            Debug.Log($"[天眼Mod] 发现负面ViewDistance修饰符: Type={modifier.Type}, Value={modifier.Value}");
                        }
                    }
                }
                
                // 移除负面修饰符
                int removedCount = 0;
                foreach (var modifier in modifiersToRemove)
                {
                    modifierCollection.Remove(modifier);
                    removedCount++;
                }
                
                Debug.Log($"[天眼Mod] 已移除 {removedCount} 个负面ViewDistance修饰符");
                
                hasModifiedItem848 = true;
                Debug.Log("[天眼Mod] ID#848装备属性修改完成！");
            }
            catch (System.Exception ex)
            {
                Debug.LogError($"[天眼Mod] 修改ID#848装备时出错: {ex.Message}\n{ex.StackTrace}");
            }
        }
        
        /// <summary>
        /// 切换天眼模式
        /// </summary>
        private void ToggleTianyan()
        {
            if (CharacterMainControl.Main == null)
            {
                Debug.LogWarning("角色未初始化");
                return;
            }
            
            if (!tianyanEnabled)
            {
                // 开启天眼模式
                EnableTianyan();
            }
            else
            {
                // 恢复正常模式
                DisableTianyan();
            }
        }
        
        /// <summary>
        /// 开启天眼模式
        /// </summary>
        private void EnableTianyan()
        {
            var character = CharacterMainControl.Main;
            
            // 保存原始视野角度（只在第一次保存）
            if (!hasStoredOriginalValues)
            {
                originalViewAngle = character.ViewAngle;
                hasStoredOriginalValues = true;
            }
            
            // 修改角色物品的属性值
            var characterItem = character.CharacterItem;
            if (characterItem != null)
            {
                // 设置视野角度为360°
                SetCharacterStat(characterItem, "ViewAngle", 360f);
            }
            
            // 关闭战争迷雾
            SetAllVision(true);
            
            // 开启天眼模式
            tianyanEnabled = true;
            
            character.PopText("开天眼咯～");
            Debug.Log("天眼模式已开启 - 视野角度360°，关闭战争迷雾");
        }
        
        /// <summary>
        /// 关闭天眼模式，恢复正常值
        /// </summary>
        private void DisableTianyan()
        {
            var character = CharacterMainControl.Main;
            var characterItem = character.CharacterItem;
            
            if (characterItem != null && hasStoredOriginalValues)
            {
                // 恢复原始视野角度
                SetCharacterStat(characterItem, "ViewAngle", originalViewAngle);
            }
            
            // 恢复战争迷雾
            SetAllVision(false);
            
            // 重置天眼模式状态
            tianyanEnabled = false;
            
            character.PopText("不开啦,不开啦");
            Debug.Log("天眼模式已关闭 - 恢复原始视野角度和战争迷雾");
        }
        
        /// <summary>
        /// 设置角色属性值
        /// </summary>
        private void SetCharacterStat(Item characterItem, string statName, float value)
        {
            var stat = characterItem.GetStat(statName);
            if (stat != null)
            {
                stat.BaseValue = value;
            }
        }
        
        /// <summary>
        /// 设置全视野（关闭或开启战争迷雾）
        /// </summary>
        /// <param name="enabled">是否启用全视野（关闭战争迷雾）</param>
        private void SetAllVision(bool enabled)
        {
            // 查找 FogOfWarManager 实例
            FogOfWarManager fogManager = Object.FindObjectOfType<FogOfWarManager>();
            
            if (fogManager != null)
            {
                // 使用反射访问私有字段 allVision
                FieldInfo allVisionField = typeof(FogOfWarManager).GetField("allVision", 
                    BindingFlags.NonPublic | BindingFlags.Instance);
                
                if (allVisionField != null)
                {
                    allVisionField.SetValue(fogManager, enabled);
                    Debug.Log($"战争迷雾设置: {(enabled ? "已关闭" : "已开启")}");
                }
                else
                {
                    Debug.LogWarning("未找到 allVision 字段");
                }
            }
            else
            {
                Debug.LogWarning("未找到 FogOfWarManager 实例");
            }
        }
    }
}