So here it is, my attempt at a better Death Recap. Excited to hear what you think!

I'll start by documenting my design / thought process a bit:
I started by thinking about what the player might actually want from this Recap which I think has two main components:
1) How did I die?
2) What can I do next time to not die?

That means we need to show the player detailed info so they can figure out the minutae of why they died but also summarize info to give nudges, i.e. if the player can easily see that they took way more magical than physical damage then next time they can use different gear.
Next how do I display the data? The obvious choice to me was a Pie chart, it makes it very easy to see relationships between datapoints which is one of the goals.
Now we need to decide how to group the data; if I just show all the instances of damage on a pie chart without grouping it will be unreadable and useless. So I thought about what kind of changes a player might implement in a "next time" scenario and grouped the data based on that:
1) am I dying to a specific mob / player? (so I can focus them next time)
2) am I dying to a specific type of damage? (so I can swap my gear next time)
3) am I dying to a specific skill? (so I can look out and try to avoid it next time)

![PXL_20250620_151549189](https://github.com/user-attachments/assets/398cd86c-4177-4ce8-94e9-73508d1370c0)
![PXL_20250620_151554499](https://github.com/user-attachments/assets/00c11d92-0291-414b-97ad-b59c4e605b83)

So we group data by source (who did the damage), by type (magical or physical) and by skill.
However just grouped like this the data is too broad on its own; knowing you took a lot of magic damage might be moot if all that damage comes from one enemy you could focus on.
To help this I decided to make it so the pie chart could be expanded, when you hover over a segment it breaks the segment down further by one level.

Now we have to choose which charts to give the player, with one layer of expanding we have 6 possible charts. We don't want to give players information overload.
I ended up going with Source by Type, Type by Source and Skill by Source, i.e. when viewing all damage dealt by type you can hover over a segment to see which enemies dealt that type of damage.
I also wanted to make sure that I could display detailed numbers together with the information; I decided to use a table that would also respond to hovering. Each big segment gets a row; hovering the row highlights the segment and vice versa.
The same system works for Effects / Crowd Control as well, we just replace the damage number with duration and the DamageType with the EffectType.

To tackle the time representation I felt like it would be worth iterating on the existing control timeline and "simply" adding health information to it: A nice line showing the players HP going down with bar segments indicating damage / healing. I would move the crowd control data under this graph (maybe with a "shadow" behind them so it's easy to see how the crowd control effects line up with the health graph). Also similarly too the pie charts I liked the idea of a table that has more specific info that highlights when you mouse over specific events in the timeline.

![PXL_20250620_151558118](https://github.com/user-attachments/assets/0d89f467-96b0-4001-858f-3ff83983267b)

And now some notes about the actual implementation:
1) I've kinda stuck with my usual style meaning get it working and then iterate and improve, as such there are stil a few sections I would consider jank or unclean code. I've generally commented these sections and given quick explanations but my focus was on making things work to get an idea for how it feels to use
2) The rule I've gone with for the most part is if it has "DeathRecap" or similar in the name its mine and I can edit it, as such there are a few data classes I've adjusted however everything should still work as before
  3) The exception to this is the DamageType class, I added a "Healing" damage type purely out of convenience for moving / reading / processing the healing data.
4) I added two extra sets of recap data based on the complex data that get even more complex to stress the system and show some of the other features of the pie charts.
5) I've adjusted the UI layouts a bit to make the UI scale nicely with screen size. I know this wasn't in the brief but I have a UHD monitor and the screen looked bad in full screen so I fixed it.
6) I've done my best to be cognizant of performance; that said there is definitely a huge hitch right now when the charts first get created, especially with the larger datasets. I profiled a bit and it's the object instantiates of all the pie segments
![image](https://github.com/user-attachments/assets/4b9744e4-3ba0-4fac-bf34-1ad14e56b0a3)
7) Two common ways to avoid this would be either to generate the charts in smaller batches asynchronously and "disguise" this delay with a fade or animation or with object pooling. 
8) Stylisticly I have tried to stick to how the window looked before, so I've used the same sprites and fonts where applicable. I've also forgone any sort of animations / transitions to match the base.
9) I've tried to use existing colors for things like avatars and icons though I'm not entirely happy with the look and readability of the chart; for a first iteration I think it's fine but I would definitely be looking to improve the look.
10) The crowd control charts are "less" finished than the damage charts, mainly notable by the bars all being red and the icons being the red sword; ideally there should be icons for the different effect types and they should be used along with the colors.
11) I've tried to limit the info a bit but think 6 pie charts is probably still too much; I'd probably look at reducing that number further or changing how the user interacts with them (maybe letting the player select the toplevel and breakdown grouping and generating the charts then)
12) While I stuck to the "2 days" given I am not going to pretend like these weren't longer than 8 hours each. I got hit with hyperfixation a bit which let me get a lot done but realistically I would expect this to have taken roughly 5 normal work days.
