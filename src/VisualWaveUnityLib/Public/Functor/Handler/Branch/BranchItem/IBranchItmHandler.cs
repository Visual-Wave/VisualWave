using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

using VisualWaveCoreLib;


namespace VisualWaveUnityLib
{
    public abstract class IBranchItmHandler : MonoBehaviour, IVisualWaveHandler
    {
        [Header("Button")]
        [SerializeField] protected Button m_button;

        protected (string GlobalVariableName, ScenarioTokenParser.GlobalVariableManipulateCommand.GlobalVariableManipulateType ManipulateType, string Value)[] m_globalVariableManipulates;
        protected (string RouteName, UInt64 ID)? m_jumpTarget;

        [Header("On Execute Scenario Line")]
        [SerializeField] protected UnityEvent<string> m_onExecuteScenarioLine;


        public abstract void Dispose();

        #region On Clicked
        public void ExecuteDefaultBranchClickedProcedure()
        {
            ExecuteGlobalVariableManupulate();
            ExecuteJump();
        }

        private void ExecuteGlobalVariableManupulate()
        {
            if(m_globalVariableManipulates == null)
            {
                return;
            }

            foreach(var manipulateTarget in m_globalVariableManipulates)
            {
                string gvName = manipulateTarget.GlobalVariableName.Replace("?GV_", string.Empty);

                switch(manipulateTarget.ManipulateType)
                {
                    case ScenarioTokenParser.GlobalVariableManipulateCommand.GlobalVariableManipulateType.Plus:
                    case ScenarioTokenParser.GlobalVariableManipulateCommand.GlobalVariableManipulateType.Minus:
                        {
                            var gvDesc = SystemResourceInterface.GetGlobalVariableDesc(gvName);
                            if(gvDesc != null)
                            {
                                switch(gvDesc.Type)
                                {
                                    case GlobalVariableDesc.GlobalVariableType.Integer:
                                        {
                                            int value = (int)gvDesc.Value + int.Parse(manipulateTarget.Value.Replace("\"", string.Empty));
                                            SystemResourceInterface.SetGlobalVariableValue(gvName, value.ToString());
                                        }
                                        break;

                                    case GlobalVariableDesc.GlobalVariableType.RealNumber:
                                        {
                                            double value = (double)gvDesc.Value + double.Parse(manipulateTarget.Value.Replace("\"", string.Empty));
                                            SystemResourceInterface.SetGlobalVariableValue(gvName, value.ToString());
                                        }
                                        break;

                                    case GlobalVariableDesc.GlobalVariableType.String:
                                    case GlobalVariableDesc.GlobalVariableType.Boolean:
                                        VWRuntimeExceptionHelper.PostScenarioError(ChiefVisualWaveManager.Instance.LastRenderedScenarioID.Value, ChiefVisualWaveManager.Instance.LastRenderedScenarioLineIndex);
                                        break;
                                }
                            }
                            else
                            {
                                VWRuntimeExceptionHelper.PostScenarioError(ChiefVisualWaveManager.Instance.LastRenderedScenarioID.Value, ChiefVisualWaveManager.Instance.LastRenderedScenarioLineIndex);
                            }
                        }
                        break;

                    case ScenarioTokenParser.GlobalVariableManipulateCommand.GlobalVariableManipulateType.Set:
                        SystemResourceInterface.SetGlobalVariableValue(gvName, manipulateTarget.Value);
                        break;
                }
            }
        }
        private void ExecuteJump()
        {
            if(m_jumpTarget.HasValue)
            {
                ChiefVisualWaveManager.Instance.JumpPlayState(m_jumpTarget.Value, 0, false);
            }
            else
            {
                ChiefVisualWaveManager.Instance.RenderVisualWaveScenarioLine();
            }
        }
        #endregion

        #region Execute Line
        public void ExecuteScenarioLine(in string line)
        {
            ScenarioTokenParser.BranchCommand.BranchCommandDesc desc = default;
            try
            {
                if (ScenarioTokenParser.BranchCommand.TryParseCommand(line, out desc))
                {
                    #region Condition Check
                    try
                    {
                        foreach (var condition in desc.Conditions)
                        {
                            if (!condition.Param_0.StartsWith("!GV_")
                                && !condition.Param_1.StartsWith("!GV_"))
                            {
                                VWRuntimeExceptionHelper.PostScenarioError(ChiefVisualWaveManager.Instance.LastRenderedScenarioID.Value, ChiefVisualWaveManager.Instance.LastRenderedScenarioLineIndex);
                            }

                            GlobalVariableDesc param_0_Desc = null;
                            if (condition.Param_0.StartsWith("!GV_"))
                            {
                                param_0_Desc = SystemResourceInterface.GetGlobalVariableDesc(condition.Param_0.Replace("!GV_", string.Empty));
                            }

                            GlobalVariableDesc param_1_Desc = null;
                            if (condition.Param_1.StartsWith("!GV_"))
                            {
                                param_1_Desc = SystemResourceInterface.GetGlobalVariableDesc(condition.Param_1.Replace("!GV_", string.Empty));
                            }

                            if (param_0_Desc != null && param_1_Desc != null)
                            {
                                if (param_0_Desc.Type != param_1_Desc.Type)
                                {
                                    VWRuntimeExceptionHelper.PostScenarioError(ChiefVisualWaveManager.Instance.LastRenderedScenarioID.Value, ChiefVisualWaveManager.Instance.LastRenderedScenarioLineIndex);
                                }

                                if (!EvaluateCondition(param_0_Desc.Type, condition.Operator, param_0_Desc.Value, param_1_Desc.Value))
                                {
                                    ChiefVisualWaveManager.Instance.ScreenControl.BranchHandler.InactiveBranchItem(this);
                                }
                            }
                            else if (param_0_Desc != null && param_1_Desc == null)
                            {
                                object rightValue = null;
                                switch (param_0_Desc.Type)
                                {
                                    case GlobalVariableDesc.GlobalVariableType.Integer:
                                        rightValue = int.Parse(condition.Param_1.Replace("\"", string.Empty));
                                        break;

                                    case GlobalVariableDesc.GlobalVariableType.RealNumber:
                                        rightValue = double.Parse(condition.Param_1.Replace("\"", string.Empty));
                                        break;

                                    case GlobalVariableDesc.GlobalVariableType.String:
                                        rightValue = condition.Param_1.Replace("\"", string.Empty);
                                        break;

                                    case GlobalVariableDesc.GlobalVariableType.Boolean:
                                        rightValue = bool.Parse(condition.Param_1.Replace("\"", string.Empty));
                                        break;
                                }

                                if (!EvaluateCondition(param_0_Desc.Type, condition.Operator, param_0_Desc.Value, rightValue))
                                {
                                    ChiefVisualWaveManager.Instance.ScreenControl.BranchHandler.InactiveBranchItem(this);
                                }
                            }
                            else if (param_0_Desc == null && param_1_Desc != null)
                            {
                                object leftValue = null;
                                switch (param_1_Desc.Type)
                                {
                                    case GlobalVariableDesc.GlobalVariableType.Integer:
                                        leftValue = int.Parse(condition.Param_0.Replace("\"", string.Empty));
                                        break;

                                    case GlobalVariableDesc.GlobalVariableType.RealNumber:
                                        leftValue = double.Parse(condition.Param_0.Replace("\"", string.Empty));
                                        break;

                                    case GlobalVariableDesc.GlobalVariableType.String:
                                        leftValue = condition.Param_0.Replace("\"", string.Empty);
                                        break;

                                    case GlobalVariableDesc.GlobalVariableType.Boolean:
                                        leftValue = bool.Parse(condition.Param_0.Replace("\"", string.Empty));
                                        break;
                                }

                                if (!EvaluateCondition(param_1_Desc.Type, condition.Operator, leftValue, param_1_Desc.Value))
                                {
                                    ChiefVisualWaveManager.Instance.ScreenControl.BranchHandler.InactiveBranchItem(this);
                                }
                            }
                            else
                            {
                                ChiefVisualWaveManager.Instance.ScreenControl.BranchHandler.InactiveBranchItem(this);
                            }
                        }
                    }
                    catch
                    {
                        VWRuntimeExceptionHelper.PostScenarioError(ChiefVisualWaveManager.Instance.LastRenderedScenarioID.Value, ChiefVisualWaveManager.Instance.LastRenderedScenarioLineIndex);
                    }
                    #endregion

                    #region Line Background Inactive
                    if (!desc.BIsLineBackgroundVisiable)
                    {
                        ChiefVisualWaveManager.Instance.ScreenControl.LineHandler.InactiveLineBackground();
                    }
                    #endregion

                    #region For On Clicked
                    m_globalVariableManipulates = desc.GlobalVariableManipulates;
                    m_jumpTarget = desc.JumpTarget;
                    #endregion
                }
            }
            catch(Exception e)
            {
                Debug.LogException(e);
            }

                m_onExecuteScenarioLine.Invoke(line);
        }

        public abstract void ResetElements();

        private bool EvaluateCondition(in GlobalVariableDesc.GlobalVariableType variableType, in ScenarioTokenParser.BranchCommand.ConditionType conditionType, in object left, in object right)
        {
            switch(variableType)
            {
                case GlobalVariableDesc.GlobalVariableType.Integer:
                    {
                        switch(conditionType)
                        {
                            case ScenarioTokenParser.BranchCommand.ConditionType.Equal:
                                return (int)left == (int)right;

                            case ScenarioTokenParser.BranchCommand.ConditionType.NotEqual:
                                return (int)left != (int)right;

                            case ScenarioTokenParser.BranchCommand.ConditionType.LeftIsLessThenRight:
                                return (int)left < (int)right;

                            case ScenarioTokenParser.BranchCommand.ConditionType.LeftIsGreaterThenRight:
                                return (int)left > (int)right;

                            case ScenarioTokenParser.BranchCommand.ConditionType.LeftIsLessOrEqualThenRight:
                                return (int)left <= (int)right;

                            case ScenarioTokenParser.BranchCommand.ConditionType.LeftIsGreaterOrEqualThenRight:
                                return (int)left >= (int)right;
                        }
                    }
                    break;

                case GlobalVariableDesc.GlobalVariableType.RealNumber:
                    {
                        switch (conditionType)
                        {
                            case ScenarioTokenParser.BranchCommand.ConditionType.Equal:
                                return (double)left == (double)right;

                            case ScenarioTokenParser.BranchCommand.ConditionType.NotEqual:
                                return (double)left != (double)right;

                            case ScenarioTokenParser.BranchCommand.ConditionType.LeftIsLessThenRight:
                                return (double)left < (double)right;

                            case ScenarioTokenParser.BranchCommand.ConditionType.LeftIsGreaterThenRight:
                                return (double)left > (double)right;

                            case ScenarioTokenParser.BranchCommand.ConditionType.LeftIsLessOrEqualThenRight:
                                return (double)left <= (double)right;

                            case ScenarioTokenParser.BranchCommand.ConditionType.LeftIsGreaterOrEqualThenRight:
                                return (double)left >= (double)right;
                        }
                    }
                    break;

                case GlobalVariableDesc.GlobalVariableType.String:
                    {
                        switch (conditionType)
                        {
                            case ScenarioTokenParser.BranchCommand.ConditionType.Equal:
                                return (string)left == (string)right;

                            case ScenarioTokenParser.BranchCommand.ConditionType.NotEqual:
                                return (string)left != (string)right;

                            case ScenarioTokenParser.BranchCommand.ConditionType.LeftIsLessThenRight:
                            case ScenarioTokenParser.BranchCommand.ConditionType.LeftIsGreaterThenRight:
                            case ScenarioTokenParser.BranchCommand.ConditionType.LeftIsLessOrEqualThenRight:
                            case ScenarioTokenParser.BranchCommand.ConditionType.LeftIsGreaterOrEqualThenRight:
                                VWRuntimeExceptionHelper.PostScenarioError(ChiefVisualWaveManager.Instance.LastRenderedScenarioID.Value, ChiefVisualWaveManager.Instance.LastRenderedScenarioLineIndex);
                                break;
                        }
                    }
                    break;

                case GlobalVariableDesc.GlobalVariableType.Boolean:
                    {
                        switch (conditionType)
                        {
                            case ScenarioTokenParser.BranchCommand.ConditionType.Equal:
                                return (bool)left == (bool)right;

                            case ScenarioTokenParser.BranchCommand.ConditionType.NotEqual:
                                return (bool)left != (bool)right;

                            case ScenarioTokenParser.BranchCommand.ConditionType.LeftIsLessThenRight:
                            case ScenarioTokenParser.BranchCommand.ConditionType.LeftIsGreaterThenRight:
                            case ScenarioTokenParser.BranchCommand.ConditionType.LeftIsLessOrEqualThenRight:
                            case ScenarioTokenParser.BranchCommand.ConditionType.LeftIsGreaterOrEqualThenRight:
                                VWRuntimeExceptionHelper.PostScenarioError(ChiefVisualWaveManager.Instance.LastRenderedScenarioID.Value, ChiefVisualWaveManager.Instance.LastRenderedScenarioLineIndex);
                                break;
                        }
                    }
                    break;
            }

            return false;
        }
        #endregion
    }
}