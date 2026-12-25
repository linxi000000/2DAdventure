using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BoarChaseState : BaseState
{
    public override void OnEnter(Enemy enemy)
    {
        currentEnemy = enemy;
        currentEnemy.currentSpeed = currentEnemy.chasespeed;
        //currentEnemy.anim.SetBool("run", true);
        currentEnemy.lostTimeCounter = currentEnemy.lostTime;

        // 防止从 Patrol 的等待状态带进 Chase
        currentEnemy.wait = false;
        currentEnemy.waitTimeCounter = currentEnemy.waitTime;

        currentEnemy.anim.SetBool("run", true);
    }
    public override void LogicUpdate()
    {
        // 玩家丢失超过 lostTime 后退出追击
        if (currentEnemy.lostTimeCounter <= 0)
        {
            currentEnemy.SwitchState(NPCState.Patrol);
            return;
        }
        //if (currentEnemy.FoundPlayer())
        //{
        //    currentEnemy.SwitchState(NPCState.Chase);
        // }

        if (!currentEnemy.physicsCheck.isGround || (currentEnemy.physicsCheck.touchLeftWall && currentEnemy.faceDir.x < 0) || (currentEnemy.physicsCheck.touchRightWall && currentEnemy.faceDir.x > 0))
        {
            //currentEnemy.transform.localScale = new Vector3(currentEnemy.faceDir.x,1,1);
            currentEnemy.transform.localScale =
                new Vector3(-currentEnemy.transform.localScale.x, currentEnemy.transform.localScale.y, currentEnemy.transform.localScale.z);
        }
        
    }
    
    
    public override void PhysicsUpdate()
    {
       
    }
    public override void OnExit()
    {
        currentEnemy.lostTimeCounter = currentEnemy.lostTime;
        currentEnemy.anim.SetBool("run", false);
    }
}
