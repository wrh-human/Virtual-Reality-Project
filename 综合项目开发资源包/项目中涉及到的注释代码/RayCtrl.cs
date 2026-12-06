using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RayCtrl : MonoBehaviour
{
   [Header("射线起始点")]
    public Transform StartPoint;
    [Header("射线瞄准目标点")]
    public Transform dot;
    [Header("射线材质球")]
    public Material GetMaterial;

    
    private LineRenderer line;//画线组件，用于描绘射线
   
    private RaycastHit hit = new RaycastHit(); //定义并存储 射线碰撞信息

    public string HitName;    //定义用以存储射线碰撞信息的字符串变量

    public static RayCtrl intance;
    void Awake()
    {
        intance = this;

    }

    // Use this for initialization
    void Start()
    {
        //画线组件初始化
        line = GetComponent<LineRenderer>(); //获取游戏物体上的画线组件
        line.material = GetMaterial;  //给 画线组件  绑定材质球
        //打开画线终点的物体
        dot.transform.gameObject.SetActive(true);

    }

    // Update is called once per frame
    void Update()
    {
        //定义射线{起始点：StartPoint物体位置，角度：StartPoint物体前方}
        Ray ray = new Ray() { origin = StartPoint.position, direction = StartPoint.forward };
        
        line.SetPosition(0, ray.origin);//将 射线起点 作为画线组件的起点

        //判断射线是否发生碰撞
        if (Physics.Raycast(ray, out hit))//碰撞-返回(射线，并将碰撞信息保存在hit中)
        {     
            GetMaterial.color = Color.green;//更改画线组件材质球颜色

            dot.position = hit.point;   //dot的位置  变更为 碰撞发生的位置

            line.SetPosition(1, dot.position);  //画线组件的终点  变更为  dot的位置
           
            HitName = hit.transform.name;   //获取碰撞物体的名称  保存到 HitName 中
        }

        //未发生碰撞
        else  
        {
            GetMaterial.color = Color.red;//更改画线组件材质球颜色
            dot.position = ray.origin + ray.direction * 2;//dot位置变更为射线起始点+方向量*2
            line.SetPosition(1, dot.position);  //画线组件的终点  变更为  dot的位置
            HitName = null;   //HitName为空
        }

        
    }
}
