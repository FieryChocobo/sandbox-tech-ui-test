So here it is, my attempt at a better Death Recap. Excited to hear what you think!

I'll start by documenting my design / thought process a bit:
I started by thinking about what the player might actually want from this Recap which I think has two main components:
1) How did I die?
2) What can I do next time to not die?

That meant we need to show the player detailed info so they can figure out the minutae of why they died but also summarize info to give nudges, i.e. if the player can easily see that they took way more magical than physical damage then next time they can use different gear.
Next how do I display the data? The obvious choice to me was a Pie chart, it makes it very easy to see relationships between datapoints which is one of the goals
Now we need to decide how to group the data; if I just show all the instances of damage on a pie chart without grouping it will be unreadable and useless. This part is more for the nudging rather than the recap, so I wanted to give players to identify
1) am I dying to a specific mob / player? (so I can focus them next time)
2) am I dying to a specific type of damage? (so I can swap my gear next time)
3) am I dying to a specific skill? (so I can look out and try to avoid it next time)

![PXL_20250620_151549189](https://github.com/user-attachments/assets/398cd86c-4177-4ce8-94e9-73508d1370c0)

So we group data by source (who did the damage), by type (magical or physical) and by skill.
However just grouped like this the data is too broad on its own; knowing you took a lot of magic damage might be moot if all that damage comes from one enemy you could focus on.
To help this I decided to make it so the pie chart could be expanded, when you hover over a segment it breaks the segment down further by one level.

![PXL_20250620_151554499](https://github.com/user-attachments/assets/00c11d92-0291-414b-97ad-b59c4e605b83)

Now we have to choose which charts to give the player, with one layer of expanding we have 6 possible charts. I think limiting a bit what the player can see is good because a) it prevents information overload and b) some are just silly (skill by type is just 1 to 1 because a skill currently only ever has one type of damage)
I ended up going with Source by Type, Type by Source and Skill by Source, i.e. when viewing all damage dealt by type you can hover over a segment to see which enemies dealt that type of damage.
I also wanted to make sure that I could display detailed numbers together with the information; I decided to use a table that would also respond to hovering. Each big segment gets a row; hovering the row highlights the segment and vice versa.
The same system works for Effects / Crowd Control as well, we just replace the damage number with duration and the DamageType with the EffectType.

//TODO: Timeline

And now some notes about the actual implementation:
1) I've kinda stuck with my usual style meaning get it working and then iterate and improve, as such there are stil a few sections I would consider jank or unclean code. I've generally commented these sections and given quick explanations but my focus was on making things work to get an idea for how it feels to use
2) The rule I've gone with for the most part is if it has "DeathRecap" or similar in the name its mine and I can edit it, as such there are a few data classes I've adjusted however everything should still work as before
  3) The exception to this is the DamageType class, I added a "Healing" damage type purely out of convenience for moving / reading / processing the healing data
4) I added an extra set of data that has healing as well as gives a few actors more actions so the charts can actually show expansions
5) I've adjusted the UI layouts a bit to make the UI scale nicely with screen size. I know this wasn't in the brief but I have a UHD monitor and the screen looked bad in full screen so I fixed it.
6) I've done my best to be cogniscent of performance; that said in the editor I do definitely get a hitch when I click the button. The profiler says it's in the EditorLoop and in the build I wasn't able to notice a pause, however I would definitely do a performance pass.
  7) The easiest (and kinda cheaty) way to avoid this would be turning the chart generation into an async and intentionally delay the window a little. This could be disguised with an animation but it would eliminate the hitching.
8) Stylisticly I have tried to stick to how the window looked before, so I've used the same sprites and fonts where applicable. I've also forgone any sort of animations / transitions to match the base.
9) The only thing I have imported should be Odin Inspector, all the code that runs at runtime is mine.
