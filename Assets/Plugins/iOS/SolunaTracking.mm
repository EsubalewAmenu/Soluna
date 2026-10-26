#import <AppTrackingTransparency/AppTrackingTransparency.h>
#import <UIKit/UIKit.h>

static bool solunaTrackingComplete = false;
extern "C" void SolunaRequestTracking()
{
    solunaTrackingComplete = false;
    dispatch_async(dispatch_get_main_queue(), ^{
        if (@available(iOS 14, *)) {
            if (ATTrackingManager.trackingAuthorizationStatus == ATTrackingManagerAuthorizationStatusNotDetermined) {
                [ATTrackingManager requestTrackingAuthorizationWithCompletionHandler:^(ATTrackingManagerAuthorizationStatus status) {
                    dispatch_async(dispatch_get_main_queue(), ^{ solunaTrackingComplete = true; });
                }];
            } else { solunaTrackingComplete = true; }
        } else { solunaTrackingComplete = true; }
    });
}
extern "C" bool SolunaTrackingComplete() { return solunaTrackingComplete; }
