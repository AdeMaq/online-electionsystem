using Microsoft.AspNetCore.Components.Web;
using OnlineElectionSystem.EventManagement;
using OnlineElectionSystem.EventManagement.Interfaces;
using OnlineElectionSystem.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;

public class EventManager : IEventManager
{

    private readonly Dictionary<string, Delegate> eventHandlers = new Dictionary<string, Delegate>();


    public void Subscribe(string eventName, Delegate handler)
    {
        if (!eventHandlers.ContainsKey(eventName))
        {
            eventHandlers[eventName] = handler;
            Console.WriteLine($"Handler subscribed for event: {eventName}");
        }
        else
        {
            Console.WriteLine($"Handler already exists for event: {eventName}");
        }
    }

    public bool TriggerEvent(string eventName, params object[] args)
    {
       
        if (eventHandlers.TryGetValue(eventName, out var action))
        {
            try
            {
                action?.DynamicInvoke(args); // Safely invoke if action is not null
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error triggering event '{eventName}': {ex.Message}");
                return false;
            }
        }
        else
        {
            Console.WriteLine($"No handler found for event: {eventName}");
            return false;
        }
    }


}
