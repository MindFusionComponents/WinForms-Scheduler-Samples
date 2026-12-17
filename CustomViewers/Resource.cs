//
// Copyright (c) 2021, MindFusion LLC - Bulgaria.
//

using System;
using System.Drawing;


namespace MindFusion.Scheduling.WinForms.Samples.CS.CustomViewers
{
	public class Resource
	{
		private Resource()
		{
			_manager = new System.Resources.ResourceManager(
				"MindFusion.Scheduling.WinForms.Samples.CS.CustomViewers.Resources", GetType().Assembly);
		}

		private static Resource Instance()
		{
			if (_instance == null)
			{
				lock (typeof(Resource))
				{
					if (_instance == null)
						_instance = new Resource();
				}
			}

			return _instance;
		}

		public static Image GetImage(string name)
		{
			Resource instance = Instance();
			if (instance == null)
				return null;

			return instance._manager.GetObject(name, null) as Image;
		}


		private static Resource _instance = null;

		private System.Resources.ResourceManager _manager = null;
	}
}
