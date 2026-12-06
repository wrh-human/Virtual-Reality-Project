using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Pvr_UnitySDKAPI;

public class Test_LineDraw : MonoBehaviour
{

    [Header("画线组件")]
    public LineRenderer line;
    [Header("目标终点-空物体最好")]
    public Transform xiaoqiu;
    [Header("需要抛出的物体")]
    public GameObject shouLei;
    [Header("材质球")]
    public Material GetMaterial;

    [Header("初始速度为15")]
    private float speed = 15;
    [Header("每次计算的时间间隔为0.1")]
    private float t = 0.1f;  //时间间隔

    // Use this for initialization
    void Start()
    {
        GetMaterial.color = Color.red;
    }

    // Update is called once per frame
    void Update()
    {

        if (Input.GetMouseButton(0) || Controller.UPvr_GetKey(1, Pvr_KeyCode.Right))
        {
            GetMaterial.color = Color.red;
            line.enabled = true;
            xiaoqiu.gameObject.SetActive(true);
            //定义list用以接收GetV3()函数的返回值
            List<Vector3> list = GetV3();
            //更改Line Renderer组件的点数
            line.positionCount = list.Count;
            //将列表中的点数放入linerenderer中
            line.SetPositions(list.ToArray());
            //将列表中的最后一个点变为小球的位置
            xiaoqiu.position = list[list.Count - 1];
        }

        if (Input.GetMouseButtonUp(0) || Controller.UPvr_GetKeyUp(1, Pvr_KeyCode.Right))
        {
            GetMaterial.color = Color.green;
            //生成一个手雷，获取其中刚体，给出初始速度
            Instantiate(shouLei, transform.position, transform.rotation).GetComponent<Rigidbody>().velocity = speed * transform.forward;
        }

    }

    List<Vector3> GetV3()
    {

        List<Vector3> list = new List<Vector3>();
        //水平方向  normalized归一化
        Vector3 shuipingDir = new Vector3(transform.forward.x, 0, transform.forward.z).normalized;
        //计算抛出物体与地面的夹角
        float angle = Vector3.Angle(transform.forward, shuipingDir);
        //计算水平速度  cos夹角度数*抛出物体时的初始速度
        float shuipingSpeed = Mathf.Cos(angle / 180 * Mathf.PI) * speed;
        //垂直方向速度  sin夹角度数*抛出物体时的初始速度
        float chuizhiSpeed = Mathf.Sin(angle / 180 * Mathf.PI) * speed;


        for (int i = 0; i < 1000; i++)
        {
            //计算每一个单位时间里的位移量
            //初始位移+水平位移+垂直位移 = 当前总位移
            //水平位移 =  水平速度*已运动的时间（=时间间隔*时间间隔的次数）*水平方向
            //某个运动时间上的速度 = 垂直速度 + 已运动时间后速度(=起始速度+速度的变化量（=加速度*时间）)
            //平均速度 = 某个运动时间上的速度/2
            //垂直位移 =平均速度*已运动时间*方向
            Vector3 pos = transform.position + (shuipingSpeed * t * i * shuipingDir) + ((chuizhiSpeed + (chuizhiSpeed + Physics.gravity.y * t * i)) / 2 * t * i * Vector3.up);
            list.Add(pos);
            //射线判断 是否到达预计位置
            //最后一个点与前一个点之间是否发生碰撞
            //保证是否有两个点
            if (i > 0)
            {
                //定义存储碰撞信息的参数hit
                RaycastHit hit;
                //计算方向向量
                Vector3 dr = list[list.Count - 1] - list[list.Count - 2];
                //检测是否发生碰撞（起点，方向，碰撞信息，长度）
                if (Physics.Raycast(list[list.Count - 2], dr, out hit, dr.magnitude))
                {
                    list[list.Count - 1] = hit.point;
                    break;
                }
            }
        }
        return list;
    }
}
