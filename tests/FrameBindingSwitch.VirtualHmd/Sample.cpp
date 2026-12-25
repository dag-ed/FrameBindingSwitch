#include <openvr.h>
#include <windows.h>
#include <cstdio>
#include <string>
using namespace vr;
int main(int argc,char** argv){
    if(argc!=2 || !getenv("VR_PATHREG_OVERRIDE") || !getenv("NMS_PHOTO_TEST_HANDS"))return 2;
    std::string base=argv[1];
    EVRInitError err;
    if(!VR_Init(&err,VRApplication_Overlay))return 3;
    auto apps=VRApplications();
    if(apps->AddApplicationManifest((base+"\\sample.vrmanifest").c_str(),true)||
       apps->IdentifyApplication(GetCurrentProcessId(),"local.frameswitch.sample"))return 4;
    auto in=VRInput();
    VRActiveActionSet_t set{};
    VRActionHandle_t bone[2]{};
    if(in->SetActionManifestPath((base+"\\sample.json").c_str())||
       in->GetActionSetHandle("/actions/test",&set.ulActionSet)||
       in->GetActionHandle("/actions/test/in/hand_l",&bone[0])||
       in->GetActionHandle("/actions/test/in/hand_r",&bone[1]))return 5;
    std::string prior;
    for(int i=0;i<1200;i++){
        if(in->UpdateActionState(&set,sizeof set,1))return 6;
        char line[192]{};
        for(int h=0;h<2;h++){
            InputSkeletalActionData_t d{};
            VRBoneTransform_t b[31]{};
            auto a=in->GetSkeletalActionData(bone[h],&d,sizeof d);
            auto e=in->GetSkeletalBoneData(bone[h],VRSkeletalTransformSpace_Parent,VRSkeletalMotionRange_WithoutController,b,31);
            sprintf_s(line+strlen(line),sizeof(line)-strlen(line),"%c active=%d err=%d/%d z=%.3f ",h?'R':'L',d.bActive,a,e,b[7].orientation.z);
        }
        if(prior!=line){printf("%s\n",line);fflush(stdout);prior=line;}
        if(GetFileAttributesA((base+"\\sample.stop").c_str())!=INVALID_FILE_ATTRIBUTES)break;
        Sleep(25);
    }
    VR_Shutdown();
}
