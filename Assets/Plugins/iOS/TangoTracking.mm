#import <AppTrackingTransparency/AppTrackingTransparency.h>
#import <UIKit/UIKit.h>

static bool tangoTrackingComplete = false;
extern "C" void TangoRequestTracking()
{
    tangoTrackingComplete = false;
    dispatch_async(dispatch_get_main_queue(), ^{
        if (@available(iOS 14, *)) {
            if (ATTrackingManager.trackingAuthorizationStatus == ATTrackingManagerAuthorizationStatusNotDetermined) {
                [ATTrackingManager requestTrackingAuthorizationWithCompletionHandler:^(ATTrackingManagerAuthorizationStatus status) {
                    dispatch_async(dispatch_get_main_queue(), ^{ tangoTrackingComplete = true; });
                }];
            } else { tangoTrackingComplete = true; }
        } else { tangoTrackingComplete = true; }
    });
}
extern "C" bool TangoTrackingComplete() { return tangoTrackingComplete; }
