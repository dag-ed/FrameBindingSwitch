#include <openvr.h>
#include <windows.h>
#include <cstdio>
using namespace vr;
int main(int argc,char** argv){
 EVRInitError e;
 auto sys=VR_Init(&e,VRApplication_Overlay); if(!sys)return 1;
 if(argc>2){VRSettings()->SetBool("dashboard","enableDashboard",argv[2][0]=='1'); Sleep(1200);}
 printf("dashboard %d available %d left %u right %u\n",VROverlay()->IsDashboardVisible(),sys->IsInputAvailable(),sys->GetTrackedDeviceIndexForControllerRole(TrackedControllerRole_LeftHand),sys->GetTrackedDeviceIndexForControllerRole(TrackedControllerRole_RightHand));
 TrackedDevicePose_t pose[64]{};sys->GetDeviceToAbsoluteTrackingPose(TrackingUniverseStanding,0,pose,64);
 for(int i=0;i<5;i++)printf("dev %d cls %d role %d conn %d valid %d x %.2f\n",i,sys->GetTrackedDeviceClass(i),sys->GetControllerRoleForTrackedDeviceIndex(i),pose[i].bDeviceIsConnected,pose[i].bPoseIsValid,pose[i].mDeviceToAbsoluteTracking.m[0][3]);
 auto in=VRInput();
 printf("manifest %d\n",in->SetActionManifestPath(argv[1]));
 VRActiveActionSet_t a{}; VRActionHandle_t b{};VRInputValueHandle_t r{};
 in->GetActionSetHandle("/actions/main",&a.ulActionSet);in->GetActionHandle("/actions/main/in/toggle",&b);in->GetInputSourceHandle("/user/hand/right",&r);
 printf("handles %llu %llu %llu\n",a.ulActionSet,b,r);
 for(int i=0;i<50;i++){
  auto err=in->UpdateActionState(&a,sizeof a,1);
  InputDigitalActionData_t d{};auto err2=in->GetDigitalActionData(b,&d,sizeof d,0);
  if(i%10==0||d.bChanged){
  VRInputValueHandle_t o[16]={};auto err3=in->GetActionOrigins(a.ulActionSet,b,o,16);
  printf("error %d %d %d origin %llu active %d state %d changed %d\n",err,err2,err3,o[0],d.bActive,d.bState,d.bChanged);}
  Sleep(55);
 }
 VR_Shutdown();
}


