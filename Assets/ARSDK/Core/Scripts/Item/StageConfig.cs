using System;
using System.Collections.Generic;
using UnityEngine;

namespace ARCeye
{
    [Serializable]
    public class StageResource
    {
        public string stage;
        public string layerInfo;
        public string ibl;
        public string mapModel;
        public string mapHeightField;
    }

    [Serializable]
    public class TransitOption
    {
        // arpg_transit_flag_t::ARPG_TRANSIT_AUTO_LINK_CUSTOM_RANGE
        private const UInt32 kAutoLinkCustomRange = 1U << 4;

        [Tooltip("Use the Custom Range enclosing a transit node as that node's transit range. " +
                 "A transit range specified in the .amproj takes precedence.")]
        public bool autoLinkCustomRange = false;

        /// 네이티브 transit_option 비트마스크로 변환한다.
        public UInt32 ToNativeFlags()
        {
            UInt32 flags = 0;

            if (autoLinkCustomRange)
            {
                flags |= kAutoLinkCustomRange;
            }

            return flags;
        }
    }

    public class StageConfig : ScriptableObject
    {
        public List<StageResource> stages = new List<StageResource>();

        public TransitOption transitOption = new TransitOption();
    }
}
