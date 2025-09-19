using HarmonyLib;
using UnityEngine;

namespace LocalClocks
{
    [HarmonyPatch(typeof(ShipItemClock))]
    public static class ClockPatch1
    {
        [HarmonyPatch("ExtraLateUpdate")]
        [HarmonyPrefix]
        public static bool Prefix(float ___amount, Transform ___hourHand, Transform ___minuteHand, ref float ___minuteCooldown)
        {
            float num = Sun.sun.globalTime;
            num += ___amount;

            float num2 = num * 2f * 15f;
            ___hourHand.localEulerAngles = new Vector3(num2 + 90f, -90f, 90f);
            if (___minuteCooldown <= 0f)
            {
                num2 = num * 2f * 15f * 12f;
                ___minuteHand.localEulerAngles = new Vector3(num2 + 90f, -90f, 90f);
                ___minuteCooldown = 1f;
            }

            ___minuteCooldown -= Time.deltaTime * Sun.sun.timescale * 60f;
            return false;
        }
    }

    [HarmonyPatch(typeof(ShipItem))]
    public static class ClockPatch0
    {
        [HarmonyPatch("AddToShop")]
        [HarmonyPostfix]
        public static void Postfix(ShipItem __instance, ShopArea shop)
        {
            if (__instance is ShipItemClock && Plugin.startLocal.Value)
            {
                float num = FloatingOriginManager.instance.GetGlobeCoords(shop.transform).x;
                num /= 15f;
                __instance.amount = num;
                Debug.Log("unpurchased clock offset = " + num);
            }
        }
    }

    [HarmonyPatch(typeof(PickupableItem))]
    public static class ClockPatch2
    {
        [HarmonyPatch("OnScroll")]
        [HarmonyPrefix]
        public static bool Fix(float input, PickupableItem __instance)
        {
            if (__instance is ShipItemClock clock && Input.GetKey(Plugin.modifier.Value))
            {

                float num = input;
                if (num > 0) num = 1;
                else if (num < 0) num = -1;
                num /= 60;

                clock.amount += num;
                Traverse.Create(clock).Field("minuteCooldown").SetValue(0f);
                return false;
            }
            return true;
        }
    }

}
