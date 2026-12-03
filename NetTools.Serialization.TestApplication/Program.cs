using Modules.Google.SearchConsole.Classes;
using NetModules.Events;
using NetTools.Serialization.Objects;
using NetTools.Serialization.TestApplication.Classes;
using NetTools.Serialization.TestApplication.Enums;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;

namespace NetTools.Serialization.TestApplication
{
    class Program
    {
        static string test1 = "[{\"id\":37247, \"id\":37247,\"date\":\"2018-03-16T10:12:08\",\"date_gmt\":\"2018-03-16T10:12:08\",\"guid\":{\"rendered\":\"http:\\/\\/freebetting.co.uk\\/?p=37247\"},\"modified\":\"2018-03-16T10:12:08\",\"modified_gmt\":\"2018-03-16T10:12:08\",\"slug\":\"ladbrokes-exclusive-double-winnings-triumph-hurdle-horse-wins\",\"status\":\"publish\",\"type\":\"post\",\"link\":\"https:\\/\\/freebetting.co.uk\\/ladbrokes-exclusive-double-winnings-triumph-hurdle-horse-wins\\/\",\"title\":{\"rendered\":\"Ladbrokes Exclusive Double your winnings on Triumph Hurdle if your horse wins!\"},\"content\":{\"rendered\":\"<p><em>To get double winnings if you bag a winner on the Triumph Hurdle, join Ladbrokes <a href=\\\"http:\\/\\/online.ladbrokes.com\\/promoRedirect?member=bellint&amp;campaign=DEFAULT&amp;channel=DEFAULT&amp;zone=13771643&amp;lp=21726427\\\" target=\\\"_blank\\\" rel=\\\"noopener\\\">using this link<\\/a><\\/em><\\/p>\\n<p>This year&#8217;s Cheltenham Festival is now drawing to a close but while there has undoubtedly been plenty of exciting racing action to keep us entertained over the past three days, there&#8217;s much more to come on the final day.<\\/p>\\n<p>Day Four of the 2018 Cheltenham Festival gets off to a flyer with the Triumph Hurdle at 1:30pm and Ladbrokes are giving all new customers the chance to grab some huge winnings on the race. Simply join Ladbrokes today and place a bet on this race, then should your horse win this bookie will double your winnings (up to a maximum of \\u00a325, paid in free bets).<\\/p>\\n<p>This is an excellent way to get started with this firm and a chance to get the final day of the festival off to the best possible start. Follow the instructions below to register with Ladbrokes and grab yourself some tidy boosted winnings on the opening race of Day Four!<\\/p>\\n<p>Here&#8217;s how to grab yourself double winnings on this afternoon&#8217;s Triumph Hurdle&#8230;<\\/p>\\n<p>&nbsp;<\\/p>\\n<p><strong>How to get double winnings on any winning horse in the Triumph Hurdle<\\/strong><\\/p>\\n<p>Click <a href=\\\"http:\\/\\/online.ladbrokes.com\\/promoRedirect?member=bellint&amp;campaign=DEFAULT&amp;channel=DEFAULT&amp;zone=13771643&amp;lp=21726427\\\" target=\\\"_blank\\\" rel=\\\"noopener\\\">this link<\\/a><\\/p>\\n<p>Register now with Ladbrokes<\\/p>\\n<p>Make a deposit<\\/p>\\n<p>Place a bet on today&#8217;s JCB Triumph Hurdle (single bets only)<\\/p>\\n<p>If your horse wins the race, you receive double winnings (additional winnings paid as free bets up to a maximum value of \\u00a325)<\\/p>\\n<p>What better way to get started with Ladbrokes?<\\/p>\\n<p>&nbsp;<\\/p>\\n<p><em><strong>Significant terms:\\u00a018+. UK&amp;IE only. Promo period 17:00 15.3.18 &#8211; 13:30 16.3.18. Certain deposit methods excluded. Single bet on Triumph Hurdle excluding Forecasts, Tricasts or Tote Dividend = double winnings as free bets up to \\u00a3\\/\\u20ac25. Additional winnings as free bets only (stake removed). Free bets used on Horse Racing only. Single free bets only. Free bets credited within 24 hours. Free bets valid for 24 hours. Free bet stake not returned. T&amp;Cs apply.<\\/strong><\\/em><\\/p>\\n\",\"protected\":false},\"excerpt\":{\"rendered\":\"<p>Join Ladbrokes today and get double your winnings up to \\u00a325 if your horse wins the Triumph Hurdle<\\/p>\\n\",\"protected\":false},\"author\":2,\"featured_media\":37248,\"comment_status\":\"open\",\"ping_status\":\"open\",\"sticky\":false,\"template\":\"\",\"format\":\"standard\",\"meta\":[],\"categories\":[12,8],\"tags\":[],\"_links\":{\"self\":[{\"href\":\"https:\\/\\/freebetting.co.uk\\/wp-json\\/wp\\/v2\\/posts\\/37247\"}],\"collection\":[{\"href\":\"https:\\/\\/freebetting.co.uk\\/wp-json\\/wp\\/v2\\/posts\"}],\"about\":[{\"href\":\"https:\\/\\/freebetting.co.uk\\/wp-json\\/wp\\/v2\\/types\\/post\"}],\"author\":[{\"embeddable\":true,\"href\":\"https:\\/\\/freebetting.co.uk\\/wp-json\\/wp\\/v2\\/users\\/2\"}],\"replies\":[{\"embeddable\":true,\"href\":\"https:\\/\\/freebetting.co.uk\\/wp-json\\/wp\\/v2\\/comments?post=37247\"}],\"version-history\":[{\"href\":\"https:\\/\\/freebetting.co.uk\\/wp-json\\/wp\\/v2\\/posts\\/37247\\/revisions\"}],\"wp:featuredmedia\":[{\"embeddable\":true,\"href\":\"https:\\/\\/freebetting.co.uk\\/wp-json\\/wp\\/v2\\/media\\/37248\"}],\"wp:attachment\":[{\"href\":\"https:\\/\\/freebetting.co.uk\\/wp-json\\/wp\\/v2\\/media?parent=37247\"}],\"wp:term\":[{\"taxonomy\":\"category\",\"embeddable\":true,\"href\":\"https:\\/\\/freebetting.co.uk\\/wp-json\\/wp\\/v2\\/categories?post=37247\"},{\"taxonomy\":\"post_tag\",\"embeddable\":true,\"href\":\"https:\\/\\/freebetting.co.uk\\/wp-json\\/wp\\/v2\\/tags?post=37247\"}],\"curies\":[{\"name\":\"wp\",\"href\":\"https:\\/\\/api.w.org\\/{rel}\",\"templated\":true}]}},{\"id\":37244,\"date\":\"2018-03-16T09:18:27\",\"date_gmt\":\"2018-03-16T09:18:27\",\"guid\":{\"rendered\":\"http:\\/\\/freebetting.co.uk\\/?p=37244\"},\"modified\":\"2018-03-16T09:18:27\",\"modified_gmt\":\"2018-03-16T09:18:27\",\"slug\":\"coral-exclusive-get-25-1-might-bite-win-gold-cup-1-bet\",\"status\":\"publish\",\"type\":\"post\",\"link\":\"https:\\/\\/freebetting.co.uk\\/coral-exclusive-get-25-1-might-bite-win-gold-cup-1-bet\\/\",\"title\":{\"rendered\":\"Coral Exclusive: Get 25\\/1 on Might Bite to win the Gold Cup (\\u00a31 bet)\"},\"content\":{\"rendered\":\"<p><em>Join Coral <a href=\\\"http:\\/\\/wlcoral.iaofr.com\\/wl\\/clk\\/?btag=a_27485b_10585&amp;aid=\\\" target=\\\"_blank\\\" rel=\\\"noopener\\\">via this link<\\/a> and get a boosted 25\\/1 on Might Bite to win the Gold Cup<\\/em><\\/p>\\n<p>With three days of top-quality Cheltenham Festival action now firmly behind us, we can focus on the highlight of the week &#8211; The Gold Cup. This is without a doubt the most eagerly-awaited race of the entire festival and leading bookie Coral are going a huge 25\\/1 on <strong>Might Bite<\\/strong> to win the race.<\\/p>\\n<p>The Nicky Henderson runner impressed in his wins this season with victories in the King George and a graduation chase at Sandown. Henderson himself is no stranger to Gold Cup glory having won the race with Bobs Worth in 2013 and Long Run two years earlier.<\\/p>\\n<p>The great news is that you can grab an amazing 25\\/1 on Might Bite to win this eagerly awaited race. Just register a brand new account with Coral bookmakers, make an initial deposit and place a \\u00a31 bet on Might Bite to win the Cheltenham Gold Cup this afternoon. If he wins, you get \\u00a325 in free bets, however should he fail to make it past the finishing post in pole position, you will receive a \\u00a35 Free Bet.<\\/p>\\n<p>Here&#8217;s how&#8230;<\\/p>\\n<p>&nbsp;<\\/p>\\n<p><strong>How you can get 25\\/1 on Might Bite to win the Gold Cup<\\/strong><\\/p>\\n<p><a href=\\\"http:\\/\\/wlcoral.iaofr.com\\/wl\\/clk\\/?btag=a_27485b_10585&amp;aid=\\\" target=\\\"_blank\\\" rel=\\\"noopener\\\">Click this link<\\/a><\\/p>\\n<p>Join Coral now<\\/p>\\n<p>Make a deposit<\\/p>\\n<p>Place a \\u00a31 bet on Might Bite to win the Gold Cup this afternoon at a boosted 25\\/1<\\/p>\\n<p>If it wins, you receive free bets worth \\u00a325, however if it loses you get a \\u00a35 free bet<\\/p>\\n<p>&nbsp;<\\/p>\\n<p><em><strong>Significant Terms: UK+IRE New Customers Only. Winning bets paid in cash based on the normal price on our website. Enhanced odds paid in free bets. Free bets valid for 4 days. Free bet stake not returned. Losing \\u00a35 free bet excludes Coral Connect customers. Certain payment methods and cashout excluded<\\/strong><\\/em><\\/p>\\n\",\"protected\":false},\"excerpt\":{\"rendered\":\"<p>Join Coral today and get a boosted 25\\/1 on Might Bite to tin the Cheltenham Gold Cup<\\/p>\\n\",\"protected\":false},\"author\":2,\"featured_media\":37245,\"comment_status\":\"open\",\"ping_status\":\"open\",\"sticky\":false,\"template\":\"\",\"format\":\"standard\",\"meta\":[],\"categories\":[12,8],\"tags\":[],\"_links\":{\"self\":[{\"href\":\"https:\\/\\/freebetting.co.uk\\/wp-json\\/wp\\/v2\\/posts\\/37244\"}],\"collection\":[{\"href\":\"https:\\/\\/freebetting.co.uk\\/wp-json\\/wp\\/v2\\/posts\"}],\"about\":[{\"href\":\"https:\\/\\/freebetting.co.uk\\/wp-json\\/wp\\/v2\\/types\\/post\"}],\"author\":[{\"embeddable\":true,\"href\":\"https:\\/\\/freebetting.co.uk\\/wp-json\\/wp\\/v2\\/users\\/2\"}],\"replies\":[{\"embeddable\":true,\"href\":\"https:\\/\\/freebetting.co.uk\\/wp-json\\/wp\\/v2\\/comments?post=37244\"}],\"version-history\":[{\"href\":\"https:\\/\\/freebetting.co.uk\\/wp-json\\/wp\\/v2\\/posts\\/37244\\/revisions\"}],\"wp:featuredmedia\":[{\"embeddable\":true,\"href\":\"https:\\/\\/freebetting.co.uk\\/wp-json\\/wp\\/v2\\/media\\/37245\"}],\"wp:attachment\":[{\"href\":\"https:\\/\\/freebetting.co.uk\\/wp-json\\/wp\\/v2\\/media?parent=37244\"}],\"wp:term\":[{\"taxonomy\":\"category\",\"embeddable\":true,\"href\":\"https:\\/\\/freebetting.co.uk\\/wp-json\\/wp\\/v2\\/categories?post=37244\"},{\"taxonomy\":\"post_tag\",\"embeddable\":true,\"href\":\"https:\\/\\/freebetting.co.uk\\/wp-json\\/wp\\/v2\\/tags?post=37244\"}],\"curies\":[{\"name\":\"wp\",\"href\":\"https:\\/\\/api.w.org\\/{rel}\",\"templated\":true}]}},{\"id\":37030,\"date\":\"2018-03-12T09:20:05\",\"date_gmt\":\"2018-03-12T09:20:05\",\"guid\":{\"rendered\":\"http:\\/\\/freebetting.co.uk\\/?p=37030\"},\"modified\":\"2018-03-15T10:45:57\",\"modified_gmt\":\"2018-03-15T10:45:57\",\"slug\":\"40-1-goal-scored-barcelona-v-chelsea\",\"status\":\"publish\",\"type\":\"post\",\"link\":\"https:\\/\\/freebetting.co.uk\\/40-1-goal-scored-barcelona-v-chelsea\\/\",\"title\":{\"rendered\":\"Get 40\\/1 Liverpool to beat Watford\"},\"content\":{\"rendered\":\"<p><em>Join Coral <a href=\\\"http:\\/\\/wlcoral.iaofr.com\\/wl\\/clk\\/?btag=a_27485b_10905&amp;aid=\\\" target=\\\"_blank\\\" rel=\\\"noopener\\\">using this link<\\/a> and get\\u00a040\\/1 for Liverpool to beat Watford.<\\/em><\\/p>\\n<p><strong>Terms &amp; Conditions: UK+IRE New Customers Only. Winning bets paid in cash based on the normal price on our website. Enhanced odds paid in free bets. Free bets valid for 4 days. Losing \\u00a35 free bet excludes Coral Connect.<\\/strong><\\/p>\\n<p><strong>How you can get 40\\/1 for Liverpool to bet Watford<\\/strong><\\/p>\\n<p><a href=\\\"http:\\/\\/wlcoral.iaofr.com\\/wl\\/clk\\/?btag=a_27485b_10905&amp;aid=\\\" target=\\\"_blank\\\" rel=\\\"noopener\\\">Click this link<\\/a><\\/p>\\n<p>Join Coral now<\\/p>\\n<p>Deposit funds<\\/p>\\n<p>Bet \\u00a31 on\\u00a0Liverpool to win<\\/p>\\n<p>If Liverpool win, you win free bets of \\u00a340<\\/p>\\n<p>If Liverpool lose, you get a free bet of \\u00a35<\\/p>\\n<p>&nbsp;<\\/p>\\n<p><a href=\\\"https:\\/\\/freebetting.co.uk\\/coral\\/\\\">Check out all the latest Coral Free Bets here<\\/a><\\/p>\\n\",\"protected\":false},\"excerpt\":{\"rendered\":\"<p>Get 40\\/1 Liverpool to beat Watford<\\/p>\\n\",\"protected\":false},\"author\":2,\"featured_media\":37214,\"comment_status\":\"open\",\"ping_status\":\"open\",\"sticky\":false,\"template\":\"\",\"format\":\"standard\",\"meta\":[],\"categories\":[12,3],\"tags\":[],\"_links\":{\"self\":[{\"href\":\"https:\\/\\/freebetting.co.uk\\/wp-json\\/wp\\/v2\\/posts\\/37030\"}],\"collection\":[{\"href\":\"https:\\/\\/freebetting.co.uk\\/wp-json\\/wp\\/v2\\/posts\"}],\"about\":[{\"href\":\"https:\\/\\/freebetting.co.uk\\/wp-json\\/wp\\/v2\\/types\\/post\"}],\"author\":[{\"embeddable\":true,\"href\":\"https:\\/\\/freebetting.co.uk\\/wp-json\\/wp\\/v2\\/users\\/2\"}],\"replies\":[{\"embeddable\":true,\"href\":\"https:\\/\\/freebetting.co.uk\\/wp-json\\/wp\\/v2\\/comments?post=37030\"}],\"version-history\":[{\"href\":\"https:\\/\\/freebetting.co.uk\\/wp-json\\/wp\\/v2\\/posts\\/37030\\/revisions\"}],\"wp:featuredmedia\":[{\"embeddable\":true,\"href\":\"https:\\/\\/freebetting.co.uk\\/wp-json\\/wp\\/v2\\/media\\/37214\"}],\"wp:attachment\":[{\"href\":\"https:\\/\\/freebetting.co.uk\\/wp-json\\/wp\\/v2\\/media?parent=37030\"}],\"wp:term\":[{\"taxonomy\":\"category\",\"embeddable\":true,\"href\":\"https:\\/\\/freebetting.co.uk\\/wp-json\\/wp\\/v2\\/categories?post=37030\"},{\"taxonomy\":\"post_tag\",\"embeddable\":true,\"href\":\"https:\\/\\/freebetting.co.uk\\/wp-json\\/wp\\/v2\\/tags?post=37030\"}],\"curies\":[{\"name\":\"wp\",\"href\":\"https:\\/\\/api.w.org\\/{rel}\",\"templated\":true}]}},{\"id\":37044,\"date\":\"2018-03-12T11:26:52\",\"date_gmt\":\"2018-03-12T11:26:52\",\"guid\":{\"rendered\":\"http:\\/\\/freebetting.co.uk\\/?p=37044\"},\"modified\":\"2018-03-15T10:49:04\",\"modified_gmt\":\"2018-03-15T10:49:04\",\"slug\":\"samcro-50-1-win-ballymore-novices-hurdle\",\"status\":\"publish\",\"type\":\"post\",\"link\":\"https:\\/\\/freebetting.co.uk\\/samcro-50-1-win-ballymore-novices-hurdle\\/\",\"title\":{\"rendered\":\"Get 50\\/1 Un De Sceaux to win Ryanair Chase\"},\"content\":{\"rendered\":\"<p>&nbsp;<\\/p>\\n<p><strong>Terms &amp; Conditions<\\/strong><br \\/>\\nUK+IRE New Customers Only. Winning bets paid in cash based on the normal price on our website. Enhanced odds paid in free bets. Free bets valid for 4 days. Losing \\u00a35 free bet excludes Coral Connect.<\\/p>\\n<p>How to claim 50\\/1 about Un De Sceaux<br \\/>\\nClick on <a href=\\\"http:\\/\\/wlcoral.iaofr.com\\/wl\\/clk\\/?btag=a_27485b_10585&amp;aid=\\\">this special Coral link<\\/a><br \\/>\\nRegister a new account with Coral<br \\/>\\nYour enhanced odds will display<\\/p>\\n<p>You can bet a maximum of \\u00a31 at these odds and it\\u2019s a great potential way of landing \\u00a350 from a tiny bet.<\\/p>\\n\",\"protected\":false},\"excerpt\":{\"rendered\":\"<p>Get 50\\/1 Un De Sceaux to win Ryanair Chase<\\/p>\\n\",\"protected\":false},\"author\":4,\"featured_media\":37215,\"comment_status\":\"open\",\"ping_status\":\"open\",\"sticky\":false,\"template\":\"\",\"format\":\"standard\",\"meta\":[],\"categories\":[12],\"tags\":[],\"_links\":{\"self\":[{\"href\":\"https:\\/\\/freebetting.co.uk\\/wp-json\\/wp\\/v2\\/posts\\/37044\"}],\"collection\":[{\"href\":\"https:\\/\\/freebetting.co.uk\\/wp-json\\/wp\\/v2\\/posts\"}],\"about\":[{\"href\":\"https:\\/\\/freebetting.co.uk\\/wp-json\\/wp\\/v2\\/types\\/post\"}],\"author\":[{\"embeddable\":true,\"href\":\"https:\\/\\/freebetting.co.uk\\/wp-json\\/wp\\/v2\\/users\\/4\"}],\"replies\":[{\"embeddable\":true,\"href\":\"https:\\/\\/freebetting.co.uk\\/wp-json\\/wp\\/v2\\/comments?post=37044\"}],\"version-history\":[{\"href\":\"https:\\/\\/freebetting.co.uk\\/wp-json\\/wp\\/v2\\/posts\\/37044\\/revisions\"}],\"wp:featuredmedia\":[{\"embeddable\":true,\"href\":\"https:\\/\\/freebetting.co.uk\\/wp-json\\/wp\\/v2\\/media\\/37215\"}],\"wp:attachment\":[{\"href\":\"https:\\/\\/freebetting.co.uk\\/wp-json\\/wp\\/v2\\/media?parent=37044\"}],\"wp:term\":[{\"taxonomy\":\"category\",\"embeddable\":true,\"href\":\"https:\\/\\/freebetting.co.uk\\/wp-json\\/wp\\/v2\\/categories?post=37044\"},{\"taxonomy\":\"post_tag\",\"embeddable\":true,\"href\":\"https:\\/\\/freebetting.co.uk\\/wp-json\\/wp\\/v2\\/tags?post=37044\"}],\"curies\":[{\"name\":\"wp\",\"href\":\"https:\\/\\/api.w.org\\/{rel}\",\"templated\":true}]}},{\"id\":36966,\"date\":\"2018-03-09T11:33:12\",\"date_gmt\":\"2018-03-09T11:33:12\",\"guid\":{\"rendered\":\"http:\\/\\/freebetting.co.uk\\/?p=36966\"},\"modified\":\"2018-03-09T12:01:00\",\"modified_gmt\":\"2018-03-09T12:01:00\",\"slug\":\"watch-rangers-v-celtic-live-online-unibet\",\"status\":\"publish\",\"type\":\"post\",\"link\":\"https:\\/\\/freebetting.co.uk\\/watch-rangers-v-celtic-live-online-unibet\\/\",\"title\":{\"rendered\":\"Watch Rangers v Celtic LIVE online with Unibet\"},\"content\":{\"rendered\":\"<p>Rangers and Celtic continue their bitter rivalry in an eagerly-awaited Old Firm clash on Sunday and leading bookie Unibet is offering new and existing customers a chance to get live coverage of the match.<\\/p>\\n<p>We&#8217;re expecting thrills and spills in abundance as these two arch-rivals lock horns for the first time this year. Celtic remain dominant on the domestic scene although their lead over the Light Blues has now been cut to just six points. Will Rangers narrow the gap even further by claiming a maximum points haul in front of their home fans on Sunday afternoon or will the Hoops once again prove their superiority over the hosts?<\\/p>\\n<p>We&#8217;ll soon be finding out!<\\/p>\\n<p>&nbsp;<\\/p>\\n<p><strong><em>To enjoy Live Streaming of Rangers v Celtic on Sunday afternoon, join Unibet today <a href=\\\"http:\\/\\/freebetting.co.uk\\/go\\/unibet\\/\\\" target=\\\"_blank\\\" rel=\\\"noopener\\\">using this link<\\/a><\\/em><\\/strong><\\/p>\\n<p>&nbsp;<\\/p>\\n<p><img class=\\\"size-medium wp-image-36970 aligncenter\\\" src=\\\"http:\\/\\/freebetting.co.uk\\/wp-content\\/uploads\\/2018\\/03\\/Free-Bet-Unibet-300x164.jpg\\\" alt=\\\"\\\" width=\\\"600\\\" height=\\\"328\\\" srcset=\\\"https:\\/\\/freebetting.co.uk\\/wp-content\\/uploads\\/2018\\/03\\/Free-Bet-Unibet-300x164.jpg 300w, https:\\/\\/freebetting.co.uk\\/wp-content\\/uploads\\/2018\\/03\\/Free-Bet-Unibet-768x420.jpg 768w, https:\\/\\/freebetting.co.uk\\/wp-content\\/uploads\\/2018\\/03\\/Free-Bet-Unibet-150x82.jpg 150w, https:\\/\\/freebetting.co.uk\\/wp-content\\/uploads\\/2018\\/03\\/Free-Bet-Unibet-50x27.jpg 50w, https:\\/\\/freebetting.co.uk\\/wp-content\\/uploads\\/2018\\/03\\/Free-Bet-Unibet.jpg 800w\\\" sizes=\\\"(max-width: 600px) 100vw, 600px\\\" \\/><\\/p>\\n<p>&nbsp;<\\/p>\\n<h3>Here&#8217;s how you can watch Rangers v Celtic LIVE<\\/h3>\\n<p>&nbsp;<\\/p>\\n<p>Head to Unibet <a href=\\\"http:\\/\\/freebetting.co.uk\\/go\\/unibet\\/\\\" target=\\\"_blank\\\" rel=\\\"noopener\\\">using this link<\\/a><\\/p>\\n<p>Log-in or create a new account<\\/p>\\n<p>On the homepage, go to &#8216;Live Streaming&#8217;<\\/p>\\n<p>Choose &#8216;Scottish Premiership&#8217;<\\/p>\\n<p>Place a bet on Rangers v Celtic and watch live coverage online from 12:00 noon<\\/p>\\n<p>It&#8217;s THAT simple<\\/p>\\n<p>&nbsp;<\\/p>\\n<p><a href=\\\"https:\\/\\/freebetting.co.uk\\/rangers-v-celtic-match-preview-free-bets\\/\\\"><img class=\\\"size-full wp-image-36974 aligncenter\\\" src=\\\"http:\\/\\/freebetting.co.uk\\/wp-content\\/uploads\\/2018\\/03\\/Gr-copy-2.jpg\\\" alt=\\\"\\\" width=\\\"260\\\" height=\\\"60\\\" srcset=\\\"https:\\/\\/freebetting.co.uk\\/wp-content\\/uploads\\/2018\\/03\\/Gr-copy-2.jpg 260w, https:\\/\\/freebetting.co.uk\\/wp-content\\/uploads\\/2018\\/03\\/Gr-copy-2-150x35.jpg 150w, https:\\/\\/freebetting.co.uk\\/wp-content\\/uploads\\/2018\\/03\\/Gr-copy-2-50x12.jpg 50w\\\" sizes=\\\"(max-width: 260px) 100vw, 260px\\\" \\/><\\/a><\\/p>\\n<p>&nbsp;<\\/p>\\n<p>This is a great way to get started with Unibet, however all new customers can also get their hands on a <strong>Welcome Bonus<\\/strong> worth up to \\u00a330. Here&#8217;s how&#8230;<\\/p>\\n<p>&nbsp;<\\/p>\\n<p>Head to Unibet <a href=\\\"http:\\/\\/freebetting.co.uk\\/go\\/unibet\\/\\\" target=\\\"_blank\\\" rel=\\\"noopener\\\">using this link<\\/a><\\/p>\\n<p>Open a new account<\\/p>\\n<p>Deposit up to \\u00a330<\\/p>\\n<p>Bet on any sports betting market at odds of 2\\/5 or more (minimum \\u00a31, maximum \\u00a330)<\\/p>\\n<p>Should your bet be successful, you will receive winnings in cash<\\/p>\\n<p>If your bet is not successful, you will receive a full refund of your losing stake as a free bet<\\/p>\\n<p>&nbsp;<\\/p>\\n<p><a href=\\\"http:\\/\\/freebetting.co.uk\\/go\\/unibet\\/\\\" target=\\\"_blank\\\" rel=\\\"noopener\\\"><img class=\\\"size-full wp-image-36976 aligncenter\\\" src=\\\"http:\\/\\/freebetting.co.uk\\/wp-content\\/uploads\\/2018\\/03\\/Gr-copy.jpg\\\" alt=\\\"\\\" width=\\\"260\\\" height=\\\"60\\\" srcset=\\\"https:\\/\\/freebetting.co.uk\\/wp-content\\/uploads\\/2018\\/03\\/Gr-copy.jpg 260w, https:\\/\\/freebetting.co.uk\\/wp-content\\/uploads\\/2018\\/03\\/Gr-copy-150x35.jpg 150w, https:\\/\\/freebetting.co.uk\\/wp-content\\/uploads\\/2018\\/03\\/Gr-copy-50x12.jpg 50w\\\" sizes=\\\"(max-width: 260px) 100vw, 260px\\\" \\/><\\/a><\\/p>\\n\",\"protected\":false},\"excerpt\":{\"rendered\":\"<p>Fancy watching live coverage of Rangers v Celtic this weekend? Sign-up with Unibet today and you can!!!<\\/p>\\n\",\"protected\":false},\"author\":2,\"featured_media\":36967,\"comment_status\":\"open\",\"ping_status\":\"open\",\"sticky\":false,\"template\":\"\",\"format\":\"standard\",\"meta\":[],\"categories\":[12,3],\"tags\":[],\"_links\":{\"self\":[{\"href\":\"https:\\/\\/freebetting.co.uk\\/wp-json\\/wp\\/v2\\/posts\\/36966\"}],\"collection\":[{\"href\":\"https:\\/\\/freebetting.co.uk\\/wp-json\\/wp\\/v2\\/posts\"}],\"about\":[{\"href\":\"https:\\/\\/freebetting.co.uk\\/wp-json\\/wp\\/v2\\/types\\/post\"}],\"author\":[{\"embeddable\":true,\"href\":\"https:\\/\\/freebetting.co.uk\\/wp-json\\/wp\\/v2\\/users\\/2\"}],\"replies\":[{\"embeddable\":true,\"href\":\"https:\\/\\/freebetting.co.uk\\/wp-json\\/wp\\/v2\\/comments?post=36966\"}],\"version-history\":[{\"href\":\"https:\\/\\/freebetting.co.uk\\/wp-json\\/wp\\/v2\\/posts\\/36966\\/revisions\"}],\"wp:featuredmedia\":[{\"embeddable\":true,\"href\":\"https:\\/\\/freebetting.co.uk\\/wp-json\\/wp\\/v2\\/media\\/36967\"}],\"wp:attachment\":[{\"href\":\"https:\\/\\/freebetting.co.uk\\/wp-json\\/wp\\/v2\\/media?parent=36966\"}],\"wp:term\":[{\"taxonomy\":\"category\",\"embeddable\":true,\"href\":\"https:\\/\\/freebetting.co.uk\\/wp-json\\/wp\\/v2\\/categories?post=36966\"},{\"taxonomy\":\"post_tag\",\"embeddable\":true,\"href\":\"https:\\/\\/freebetting.co.uk\\/wp-json\\/wp\\/v2\\/tags?post=36966\"}],\"curies\":[{\"name\":\"wp\",\"href\":\"https:\\/\\/api.w.org\\/{rel}\",\"templated\":true}]}},{\"id\":36893,\"date\":\"2018-03-07T16:19:36\",\"date_gmt\":\"2018-03-07T16:19:36\",\"guid\":{\"rendered\":\"http:\\/\\/freebetting.co.uk\\/?p=36893\"},\"modified\":\"2018-03-07T16:34:24\",\"modified_gmt\":\"2018-03-07T16:34:24\",\"slug\":\"coral-exclusive-back-manchester-city-40-1-beat-stoke-city\",\"status\":\"publish\",\"type\":\"post\",\"link\":\"https:\\/\\/freebetting.co.uk\\/coral-exclusive-back-manchester-city-40-1-beat-stoke-city\\/\",\"title\":{\"rendered\":\"Coral Exclusive: Back Manchester City at 40\\/1 to beat Stoke City\"},\"content\":{\"rendered\":\"<p><em>To get 40\\/1 on Manchester City to beat Stoke City, just <a href=\\\"http:\\/\\/wlcoral.iaofr.com\\/wl\\/clk\\/?btag=a_27485b_10905&amp;aid=\\\" target=\\\"_blank\\\" rel=\\\"noopener\\\">click this link<\\/a> and open a new Coral account<\\/em><\\/p>\\n<p><strong>Offer available from 08:00 Monday 12th March to 20:00 Monday 12th March<\\/strong><\\/p>\\n<p>Manchester City are fast closing in on the Premier League title and they will be in no mood to let anyone stand in their way. The Citizens hammered Arsenal 3-0 in the final of the Carabao Cup earlier this month to clinch their first piece of silverware and they followed this by once again thrashing the Gunners by the same scoreline in the Premier League. Pep Guardiola&#8217;s men eased past Chelsea to the tune of 1-0 in their last outing and we don&#8217;t envisage them having too many problems when they face Stoke City at the Bet365 Stadium on Monday evening. Indeed the Citizens have suffered just a single defeat in their Premier League campaign (losing 4-3 at Liverpool in January) and most pundits believe that this will prove their only blemish on an otherwise excellent top-flight campaign.<\\/p>\\n<p>Will it be three more points for Manchester City when they head to the Potteries on Monday evening? The bookies certainly think so with the Citizens huge odds-on favourites at 2\\/9 to beat a Stoke City side which sit second-from-bottom of the Premier League, however by joining Coral you can back Pep Guardiola&#8217;s men at a boosted 40\\/1 to collect all three points at the Bet365 Stadium.<\\/p>\\n<p>Here&#8217;s how&#8230;<\\/p>\\n<p>&nbsp;<\\/p>\\n<p><strong>How you can back Manchester City at 40\\/1 to beat Stoke City<\\/strong><\\/p>\\n<p><a href=\\\"http:\\/\\/wlcoral.iaofr.com\\/wl\\/clk\\/?btag=a_27485b_10905&amp;aid=\\\" target=\\\"_blank\\\" rel=\\\"noopener\\\">Click this link<\\/a><\\/p>\\n<p>Join Coral and make a deposit (min \\u00a35)<\\/p>\\n<p>Bet \\u00a31 on Manchester City to beat Stoke City in their Premier League meeting on Monday evening at a massive 40\\/1<\\/p>\\n<p>If the Citizens beat the Potters at the Bet365 Stadium, you win \\u00a340 in Free Bets<\\/p>\\n<p>If man City lose or draw, you get \\u00a35 in <a href=\\\"https:\\/\\/freebetting.co.uk\\\">Free Bets<\\/a><\\/p>\\n<p>&nbsp;<\\/p>\\n<p>Head to our <a href=\\\"https:\\/\\/freebetting.co.uk\\\">Free Bet<\\/a> page for more exclusive Stoke City v Manchester City offers<\\/p>\\n\",\"protected\":false},\"excerpt\":{\"rendered\":\"<p>Join Coral and get a boosted 40\\/1 on Manchester City to beat Stoke City on Monday<\\/p>\\n\",\"protected\":false},\"author\":2,\"featured_media\":36894,\"comment_status\":\"open\",\"ping_status\":\"open\",\"sticky\":false,\"template\":\"\",\"format\":\"standard\",\"meta\":[],\"categories\":[12,3],\"tags\":[],\"_links\":{\"self\":[{\"href\":\"https:\\/\\/freebetting.co.uk\\/wp-json\\/wp\\/v2\\/posts\\/36893\"}],\"collection\":[{\"href\":\"https:\\/\\/freebetting.co.uk\\/wp-json\\/wp\\/v2\\/posts\"}],\"about\":[{\"href\":\"https:\\/\\/freebetting.co.uk\\/wp-json\\/wp\\/v2\\/types\\/post\"}],\"author\":[{\"embeddable\":true,\"href\":\"https:\\/\\/freebetting.co.uk\\/wp-json\\/wp\\/v2\\/users\\/2\"}],\"replies\":[{\"embeddable\":true,\"href\":\"https:\\/\\/freebetting.co.uk\\/wp-json\\/wp\\/v2\\/comments?post=36893\"}],\"version-history\":[{\"href\":\"https:\\/\\/freebetting.co.uk\\/wp-json\\/wp\\/v2\\/posts\\/36893\\/revisions\"}],\"wp:featuredmedia\":[{\"embeddable\":true,\"href\":\"https:\\/\\/freebetting.co.uk\\/wp-json\\/wp\\/v2\\/media\\/36894\"}],\"wp:attachment\":[{\"href\":\"https:\\/\\/freebetting.co.uk\\/wp-json\\/wp\\/v2\\/media?parent=36893\"}],\"wp:term\":[{\"taxonomy\":\"category\",\"embeddable\":true,\"href\":\"https:\\/\\/freebetting.co.uk\\/wp-json\\/wp\\/v2\\/categories?post=36893\"},{\"taxonomy\":\"post_tag\",\"embeddable\":true,\"href\":\"https:\\/\\/freebetting.co.uk\\/wp-json\\/wp\\/v2\\/tags?post=36893\"}],\"curies\":[{\"name\":\"wp\",\"href\":\"https:\\/\\/api.w.org\\/{rel}\",\"templated\":true}]}},{\"id\":36886,\"date\":\"2018-03-07T15:47:34\",\"date_gmt\":\"2018-03-07T15:47:34\",\"guid\":{\"rendered\":\"http:\\/\\/freebetting.co.uk\\/?p=36886\"},\"modified\":\"2018-03-07T15:54:52\",\"modified_gmt\":\"2018-03-07T15:54:52\",\"slug\":\"coral-exclusive-get-28-1-goal-scored-bournemouth-v-spurs\",\"status\":\"publish\",\"type\":\"post\",\"link\":\"https:\\/\\/freebetting.co.uk\\/coral-exclusive-get-28-1-goal-scored-bournemouth-v-spurs\\/\",\"title\":{\"rendered\":\"Coral Exclusive: Get 28\\/1 on a goal to be scored in Bournemouth v Spurs\"},\"content\":{\"rendered\":\"<p><em>Join Coral by <a href=\\\"http:\\/\\/wlcoral.iaofr.com\\/wl\\/clk\\/?btag=a_27485b_10905&amp;aid=\\\" target=\\\"_blank\\\" rel=\\\"noopener\\\">clicking on this link<\\/a> and get 28\\/1 on a goal to be scored in AFC Bournemouth v Tottenham Hotspur on Sunday<\\/em><\\/p>\\n<p><em><strong>Offer available from 13:30 Saturday 10th March to 16:00 Sunday 11th March<\\/strong><\\/em><\\/p>\\n<p>&nbsp;<\\/p>\\n<p>Tottenham Hotspur are flying high in the Premier League with Mauricio Pochettino&#8217;s men having leapfrogged Chelsea into the top-four following back-to-back league wins over Arsenal, Crystal Palace and Huddersfield Town. Indeed Spurs have now gone unbeaten in their last seventeen competitive outings and we envisage them having a relatively easy time of things when they travel to the south coast to take on AFC Bournemouth this weekend.<\\/p>\\n<p>Pochettino&#8217;s side have been banging in plenty of goals along the way and we see no reason to believe that this won&#8217;t be the case on Sunday afternoon and the great news is that you can get 28\\/1 on either Tottenham Hotspur or AFC Bournemouth scoring in this weekend&#8217;s Premier League meeting at Dean Court.<\\/p>\\n<p>Bournemouth have also been amongst the goals in recent weeks with the Cherries putting three past Chelsea without reply in late January. They have scored in each of their last six outings and we expect them to add to the goal tally on Sunday.<\\/p>\\n<p>Join Coral today and you can get a boosted 28\\/1 on either Bournemouth or Tottenham Hotspur finding the back of the net this weekend. Follow the instructions set out below and this massive price boost can be yours&#8230;<\\/p>\\n<p>&nbsp;<\\/p>\\n<p><strong>How you can get 28\\/1 on a goal to be scored in AFC Bournemouth v Tottenham Hotspur<\\/strong><\\/p>\\n<p>Click <a href=\\\"http:\\/\\/wlcoral.iaofr.com\\/wl\\/clk\\/?btag=a_27485b_10905&amp;aid=\\\" target=\\\"_blank\\\" rel=\\\"noopener\\\">this Coral link<\\/a><\\/p>\\n<p>Register with this bookmaker<\\/p>\\n<p>Make an initial deposit of funds<\\/p>\\n<p>Bet \\u00a31 that a goal is scored in AFC Bournemouth v Tottenham Hotspur on Sunday afternoon at a boosted 28\\/1<\\/p>\\n<p>If either side finds the net this weekend, you win free bets of \\u00a328<\\/p>\\n<p>If Bournemouth v Spurs ends goal-less, you get a \\u00a35 Free Bet<\\/p>\\n<p>&nbsp;<\\/p>\\n<p>All the best Bournemouth v Tottenham Hotspur offers can be found at our <a href=\\\"https:\\/\\/freebetting.co.uk\\\">Free Bet<\\/a> page<\\/p>\\n\",\"protected\":false},\"excerpt\":{\"rendered\":\"<p>Join Coral and get 28\\/1 on a goal to be scored on AFC Bournemouth v Tottenham Hotspur<\\/p>\\n\",\"protected\":false},\"author\":2,\"featured_media\":36888,\"comment_status\":\"open\",\"ping_status\":\"open\",\"sticky\":false,\"template\":\"\",\"format\":\"standard\",\"meta\":[],\"categories\":[12,3],\"tags\":[],\"_links\":{\"self\":[{\"href\":\"https:\\/\\/freebetting.co.uk\\/wp-json\\/wp\\/v2\\/posts\\/36886\"}],\"collection\":[{\"href\":\"https:\\/\\/freebetting.co.uk\\/wp-json\\/wp\\/v2\\/posts\"}],\"about\":[{\"href\":\"https:\\/\\/freebetting.co.uk\\/wp-json\\/wp\\/v2\\/types\\/post\"}],\"author\":[{\"embeddable\":true,\"href\":\"https:\\/\\/freebetting.co.uk\\/wp-json\\/wp\\/v2\\/users\\/2\"}],\"replies\":[{\"embeddable\":true,\"href\":\"https:\\/\\/freebetting.co.uk\\/wp-json\\/wp\\/v2\\/comments?post=36886\"}],\"version-history\":[{\"href\":\"https:\\/\\/freebetting.co.uk\\/wp-json\\/wp\\/v2\\/posts\\/36886\\/revisions\"}],\"wp:featuredmedia\":[{\"embeddable\":true,\"href\":\"https:\\/\\/freebetting.co.uk\\/wp-json\\/wp\\/v2\\/media\\/36888\"}],\"wp:attachment\":[{\"href\":\"https:\\/\\/freebetting.co.uk\\/wp-json\\/wp\\/v2\\/media?parent=36886\"}],\"wp:term\":[{\"taxonomy\":\"category\",\"embeddable\":true,\"href\":\"https:\\/\\/freebetting.co.uk\\/wp-json\\/wp\\/v2\\/categories?post=36886\"},{\"taxonomy\":\"post_tag\",\"embeddable\":true,\"href\":\"https:\\/\\/freebetting.co.uk\\/wp-json\\/wp\\/v2\\/tags?post=36886\"}],\"curies\":[{\"name\":\"wp\",\"href\":\"https:\\/\\/api.w.org\\/{rel}\",\"templated\":true}]}},{\"id\":36883,\"date\":\"2018-03-07T15:24:13\",\"date_gmt\":\"2018-03-07T15:24:13\",\"guid\":{\"rendered\":\"http:\\/\\/freebetting.co.uk\\/?p=36883\"},\"modified\":\"2018-03-07T15:40:31\",\"modified_gmt\":\"2018-03-07T15:40:31\",\"slug\":\"coral-exclusive-get-25-1-yellow-card-shown-man-utd-v-liverpool\",\"status\":\"publish\",\"type\":\"post\",\"link\":\"https:\\/\\/freebetting.co.uk\\/coral-exclusive-get-25-1-yellow-card-shown-man-utd-v-liverpool\\/\",\"title\":{\"rendered\":\"Coral Exclusive: Get 25\\/1 on a yellow card to be shown in Man Utd v Liverpool\"},\"content\":{\"rendered\":\"<p>To get 25\\/1 on a yellow card being shown in Manchester United v Liverpool on Saturday, join Coral <a href=\\\"http:\\/\\/wlcoral.iaofr.com\\/wl\\/clk\\/?btag=a_27485b_10905&amp;aid=\\\" target=\\\"_blank\\\" rel=\\\"noopener\\\">using this link<\\/a><\\/p>\\n<p><em><strong>Offer available from 19:45, Wednesday 7th March to 13:30, Saturday 10th March<\\/strong><\\/em><\\/p>\\n<p>Arch-rivals Manchester United and Liverpool lock horns in the Premier League on Saturday afternoon with both sides looking to further cement their top-three positions. Indeed just two points separate the two sides, making this a real six-pointer and the good news is that you can grab yourself some big winnings thanks to Coral&#8217;s latest new-customer offer.<\\/p>\\n<p>Red Devils boss Jose Mourinho will be mindful of the fact that he can&#8217;t allow the Reds to have much of the ball given that this approach failed to work in the meeting with Manchester City earlier this season. Jurgen Klopp&#8217;s men have been scoring freely on their travels this term and it will be up to the solid home defence to keep them at bay, however this usually turns out to be a pretty bad tempered affair and we wouldn&#8217;t be surprised were we to see a few cards handed out at Old Trafford.<\\/p>\\n<p>You can be in the winnings should any player be booked in the match with Coral going a boosted 25\\/1 that any player is shown a yellow card at any point. Register today, make a deposit and bet 31 on any player to be yellow-carded at Old Trafford on Saturday afternoon. Here&#8217;s how&#8230;<\\/p>\\n<p>&nbsp;<\\/p>\\n<p><strong>How you can get 25\\/1 on a yellow card to be shown in Manchester United v Liverpool this weekend<\\/strong><\\/p>\\n<p>Join Coral <a href=\\\"http:\\/\\/wlcoral.iaofr.com\\/wl\\/clk\\/?btag=a_27485b_10905&amp;aid=\\\" target=\\\"_blank\\\" rel=\\\"noopener\\\">via this link<\\/a><\\/p>\\n<p>Deposit funds<\\/p>\\n<p>Bet \\u00a31 on a yellow card being shown when Manchester United face Liverpool on Saturday afternoon at a boosted 25\\/1<\\/p>\\n<p>If any player from either side is shown a yellow cars at Old Trafford this weekend, you win free bets of \\u00a325<\\/p>\\n<p>If no player gets a booking, you get a \\u00a35 <a href=\\\"https:\\/\\/freebetting.co.uk\\\">Free Bet<\\/a><\\/p>\\n<p>&nbsp;<\\/p>\\n<p>Check out the best Man Utd v Liverpool special offers at the <a href=\\\"https:\\/\\/freebetting.co.uk\\\">Free Bet<\\/a> page<\\/p>\\n\",\"protected\":false},\"excerpt\":{\"rendered\":\"<p>Join Coral and get 25\\/1 on a yellow card to be shown in Manchester United v Liverpool this weekend<\\/p>\\n\",\"protected\":false},\"author\":2,\"featured_media\":36884,\"comment_status\":\"open\",\"ping_status\":\"open\",\"sticky\":false,\"template\":\"\",\"format\":\"standard\",\"meta\":[],\"categories\":[12,3],\"tags\":[],\"_links\":{\"self\":[{\"href\":\"https:\\/\\/freebetting.co.uk\\/wp-json\\/wp\\/v2\\/posts\\/36883\"}],\"collection\":[{\"href\":\"https:\\/\\/freebetting.co.uk\\/wp-json\\/wp\\/v2\\/posts\"}],\"about\":[{\"href\":\"https:\\/\\/freebetting.co.uk\\/wp-json\\/wp\\/v2\\/types\\/post\"}],\"author\":[{\"embeddable\":true,\"href\":\"https:\\/\\/freebetting.co.uk\\/wp-json\\/wp\\/v2\\/users\\/2\"}],\"replies\":[{\"embeddable\":true,\"href\":\"https:\\/\\/freebetting.co.uk\\/wp-json\\/wp\\/v2\\/comments?post=36883\"}],\"version-history\":[{\"href\":\"https:\\/\\/freebetting.co.uk\\/wp-json\\/wp\\/v2\\/posts\\/36883\\/revisions\"}],\"wp:featuredmedia\":[{\"embeddable\":true,\"href\":\"https:\\/\\/freebetting.co.uk\\/wp-json\\/wp\\/v2\\/media\\/36884\"}],\"wp:attachment\":[{\"href\":\"https:\\/\\/freebetting.co.uk\\/wp-json\\/wp\\/v2\\/media?parent=36883\"}],\"wp:term\":[{\"taxonomy\":\"category\",\"embeddable\":true,\"href\":\"https:\\/\\/freebetting.co.uk\\/wp-json\\/wp\\/v2\\/categories?post=36883\"},{\"taxonomy\":\"post_tag\",\"embeddable\":true,\"href\":\"https:\\/\\/freebetting.co.uk\\/wp-json\\/wp\\/v2\\/tags?post=36883\"}],\"curies\":[{\"name\":\"wp\",\"href\":\"https:\\/\\/api.w.org\\/{rel}\",\"templated\":true}]}},{\"id\":36877,\"date\":\"2018-03-07T14:29:44\",\"date_gmt\":\"2018-03-07T14:29:44\",\"guid\":{\"rendered\":\"http:\\/\\/freebetting.co.uk\\/?p=36877\"},\"modified\":\"2018-03-07T14:30:44\",\"modified_gmt\":\"2018-03-07T14:30:44\",\"slug\":\"william-hill-exclusive-double-winnings-supreme-novices-hurdle-cheltenham\",\"status\":\"publish\",\"type\":\"post\",\"link\":\"https:\\/\\/freebetting.co.uk\\/william-hill-exclusive-double-winnings-supreme-novices-hurdle-cheltenham\\/\",\"title\":{\"rendered\":\"William Hill Exclusive: Double Your Winnings on Supreme Novices&#8217; Hurdle at Cheltenham\"},\"content\":{\"rendered\":\"<p><em>Visit William Hill <a href=\\\"https:\\/\\/promotions.williamhill.com\\/offer\\/double-your-winnings-cheltenham?cid=eml-spo-SBSHC-gen-oth-non-new-060318-non-img-1-2\\\" target=\\\"_blank\\\" rel=\\\"noopener\\\">using this link<\\/a> and Double Your Winnings on the Supreme Novices&#8217; Hurdle on Day One of the Cheltenham Festival<\\/em><\\/p>\\n<p>The 2018 Cheltenham Festival is now just a few days away and the leading bookmakers are falling over themselves to bring the eager punter some enticing free bet offers and promotions. One of the very best comes from leading bookie William Hill who are offering &#8216;Double Your Winnings&#8217; on the Supreme Novices&#8217; Hurdle up to a maximum of \\u00a3100.<\\/p>\\n<p>Simply place a bet on this race at any point prior to the start of this race on Day One of the 2018 Cheltenham Festival and you will see your winnings Doubled, with this bonus amount paid <strong>IN CASH!!!<\\/strong><\\/p>\\n<p>With four days of top-quality racing to look forward to at Cheltenham, this is a great way to get \\u00a0the coffers boosted. If you don&#8217;t already have a William Hill account, you can also enjoy a great welcome offer. Sign-up now, bet an initial \\u00a310 and get Free Bets to the value of \\u00a330 once registered.<\\/p>\\n<p>&nbsp;<\\/p>\\n<p><strong>How you can Double Your Winnings on the Supreme Novices&#8217; Hurdle<\\/strong><\\/p>\\n<p>Visit William Hill <a href=\\\"https:\\/\\/promotions.williamhill.com\\/offer\\/double-your-winnings-cheltenham?cid=eml-spo-SBSHC-gen-oth-non-new-060318-non-img-1-2\\\" target=\\\"_blank\\\" rel=\\\"noopener\\\">using this link<\\/a><\\/p>\\n<p>Log-in or open a new account<\\/p>\\n<p>Make an initial deposit<\\/p>\\n<p>Place an initial bet on the Supreme Novices&#8217; Hurdle on Day One at the Cheltenham Festival (single or each-way)<\\/p>\\n<p>Any winnings from this first qualifying bet will be doubled (following the deduction of the initial stake) up to a maximum value of \\u00a3100 &#8211; <strong>Paid in CASH!!!<\\/strong><\\/p>\\n<p>For example, if you place a \\u00a310 bet at 10\\/1 and you grab a winner, you will receive winnings of \\u00a3100 PLUS Bonus Winnings of an additional \\u00a3100<\\/p>\\n<p>You can only participate in this promotion once, however it is a great chance to boost your winnings on Day One of the 2018 Cheltenham Festival<\\/p>\\n<p>&nbsp;<\\/p>\\n<p><strong>Terms and Conditions<\\/strong><\\/p>\\n<p><em>Applies only to the first bet you place on Supreme Novices&#8217; Hurdle at Cheltenham that meets the qualifying criteria.<\\/em><br \\/>\\n<em>Bet must be placed between 18:00 on 2 March and the start of the Supreme Novices&#8217; Hurdle to qualify.<\\/em><br \\/>\\n<em>Winnings from your first qualifying bet will be doubled (after deduction of your initial stake).<\\/em><br \\/>\\n<em>Maximum bonus, paid in cash, is \\u00a3100.<\\/em><br \\/>\\n<em>To qualify, your bet must be Win &amp; Each Way Singles Only, Racecard Markets only<\\/em><br \\/>\\n<em>Bets can be placed with a free bet but any winnings will be less the initial stake.<\\/em><br \\/>\\n<em>If you Cash in your bet you will not qualify to receive double winnings.<\\/em><br \\/>\\n<em>Applies to bets placed on Mobile, Online and not in shops (including self-service betting terminals).<\\/em><br \\/>\\n<em>If your first bet becomes a non-runner, the offer will run onto your next bet placed. If you do not place another bet on the Supreme Novices&#8217; Hurdle you will be unable to participate further in the promotion.<\\/em><br \\/>\\n<em>In the case of multiple bets being struck at the same time, your qualifying bet will be the one with the lowest receipt number.<\\/em><br \\/>\\n<em>Customers who have not been informed of Account Restrictions only.<\\/em><br \\/>\\n<em>Offer available to UK and Irish customers only.<\\/em><br \\/>\\n<em>Currency restrictions apply.<\\/em><br \\/>\\n<em>Terms and conditions apply.<\\/em><\\/p>\\n\",\"protected\":false},\"excerpt\":{\"rendered\":\"<p>Join William Hill today and Double Your Winnings on the Supreme Novices&#8217; Hurdle at Cheltenham Festival next week<\\/p>\\n\",\"protected\":false},\"author\":2,\"featured_media\":36878,\"comment_status\":\"open\",\"ping_status\":\"open\",\"sticky\":false,\"template\":\"\",\"format\":\"standard\",\"meta\":[],\"categories\":[12,8],\"tags\":[],\"_links\":{\"self\":[{\"href\":\"https:\\/\\/freebetting.co.uk\\/wp-json\\/wp\\/v2\\/posts\\/36877\"}],\"collection\":[{\"href\":\"https:\\/\\/freebetting.co.uk\\/wp-json\\/wp\\/v2\\/posts\"}],\"about\":[{\"href\":\"https:\\/\\/freebetting.co.uk\\/wp-json\\/wp\\/v2\\/types\\/post\"}],\"author\":[{\"embeddable\":true,\"href\":\"https:\\/\\/freebetting.co.uk\\/wp-json\\/wp\\/v2\\/users\\/2\"}],\"replies\":[{\"embeddable\":true,\"href\":\"https:\\/\\/freebetting.co.uk\\/wp-json\\/wp\\/v2\\/comments?post=36877\"}],\"version-history\":[{\"href\":\"https:\\/\\/freebetting.co.uk\\/wp-json\\/wp\\/v2\\/posts\\/36877\\/revisions\"}],\"wp:featuredmedia\":[{\"embeddable\":true,\"href\":\"https:\\/\\/freebetting.co.uk\\/wp-json\\/wp\\/v2\\/media\\/36878\"}],\"wp:attachment\":[{\"href\":\"https:\\/\\/freebetting.co.uk\\/wp-json\\/wp\\/v2\\/media?parent=36877\"}],\"wp:term\":[{\"taxonomy\":\"category\",\"embeddable\":true,\"href\":\"https:\\/\\/freebetting.co.uk\\/wp-json\\/wp\\/v2\\/categories?post=36877\"},{\"taxonomy\":\"post_tag\",\"embeddable\":true,\"href\":\"https:\\/\\/freebetting.co.uk\\/wp-json\\/wp\\/v2\\/tags?post=36877\"}],\"curies\":[{\"name\":\"wp\",\"href\":\"https:\\/\\/api.w.org\\/{rel}\",\"templated\":true}]}},{\"id\":36872,\"date\":\"2018-03-07T13:39:55\",\"date_gmt\":\"2018-03-07T13:39:55\",\"guid\":{\"rendered\":\"http:\\/\\/freebetting.co.uk\\/?p=36872\"},\"modified\":\"2018-03-07T13:45:57\",\"modified_gmt\":\"2018-03-07T13:45:57\",\"slug\":\"coral-exclusive-get-28-1-goal-scored-spurs-v-juventus-1-bet\",\"status\":\"publish\",\"type\":\"post\",\"link\":\"https:\\/\\/freebetting.co.uk\\/coral-exclusive-get-28-1-goal-scored-spurs-v-juventus-1-bet\\/\",\"title\":{\"rendered\":\"Coral Exclusive: Get 28\\/1 on a goal to be scored in Spurs v Juventus (\\u00a31 bet)\"},\"content\":{\"rendered\":\"<p><em><a href=\\\"http:\\/\\/wlcoral.iaofr.com\\/wl\\/clk\\/?btag=a_27485b_10905&amp;aid=\\\" target=\\\"_blank\\\" rel=\\\"noopener\\\">Click this link<\\/a>, join Coral today and get a huge 28\\/1 on a goal to be scored in Tottenham Hotspur v Juventus<\\/em><\\/p>\\n<p>It&#8217;s Champions League time for Tottenham Hotspur tonight when they welcome Serie A outfit Juventus to the national stadium and Mauricio Pochettino will be confident that his side can make it through to the last-eight of the competition in front of the home fans. Nevertheless they will certainly have their work cut-out with visitors Juventus desperate to avenge for their late collapse against the North Londoners in their last meeting.<\\/p>\\n<p>Spurs found themselves two goals down in the opening ten minutes at the Juventus Stadium, however they fought back valiantly to force a share of the spoils and with two valuable away goals to their name, most pundits confidently predict that the hosts will wing their way into the quarter-finals tonight.<\\/p>\\n<p>With four goals in the last meeting of these sides, we&#8217;re expecting to see plenty of goal-mouth action in this match and the great news is that you can get a huge 28\\/1 that at least one goal is scored at Wembley Stadium tonight. Join Coral now and you can bet \\u00a31 on either Tottenham Hotspur or Juventus to get onto the scoresheet tonight at this huge boosted price. Here&#8217;s how&#8230;<\\/p>\\n<p>&nbsp;<\\/p>\\n<p><strong>How to get 28\\/1 on a goal to be scored in Tottenham Hotspur v Juventus tonight<\\/strong><\\/p>\\n<p>Click this <a href=\\\"http:\\/\\/wlcoral.iaofr.com\\/wl\\/clk\\/?btag=a_27485b_10905&amp;aid=\\\" target=\\\"_blank\\\" rel=\\\"noopener\\\">Coral link<\\/a><\\/p>\\n<p>Open an account today<\\/p>\\n<p>Deposit funds (minimum \\u00a35)<\\/p>\\n<p>Bet \\u00a31 on a goal being scored in tonight&#8217;s Champions League clash between Tottenham Hotspur and Juventus at a massive boosted 28\\/1<\\/p>\\n<p>If either Spurs of Juve find the back of the net at Wembley this evening, you win \\u00a328 (in free bets)<\\/p>\\n<p>If neither side scores, a \\u00a35 Free Bet will be credited to your new account<\\/p>\\n<p>&nbsp;<\\/p>\\n<p>Head to our <a href=\\\"https:\\/\\/freebetting.co.uk\\\">Free Bet<\\/a> page and check out all the best Spurs v Juventus offers<\\/p>\\n\",\"protected\":false},\"excerpt\":{\"rendered\":\"<p>Join Coral today and get a massive 28\\/1 on a goal to be scored in Spurs v Juventus tonight<\\/p>\\n\",\"protected\":false},\"author\":2,\"featured_media\":36873,\"comment_status\":\"open\",\"ping_status\":\"open\",\"sticky\":false,\"template\":\"\",\"format\":\"standard\",\"meta\":[],\"categories\":[12,3],\"tags\":[],\"_links\":{\"self\":[{\"href\":\"https:\\/\\/freebetting.co.uk\\/wp-json\\/wp\\/v2\\/posts\\/36872\"}],\"collection\":[{\"href\":\"https:\\/\\/freebetting.co.uk\\/wp-json\\/wp\\/v2\\/posts\"}],\"about\":[{\"href\":\"https:\\/\\/freebetting.co.uk\\/wp-json\\/wp\\/v2\\/types\\/post\"}],\"author\":[{\"embeddable\":true,\"href\":\"https:\\/\\/freebetting.co.uk\\/wp-json\\/wp\\/v2\\/users\\/2\"}],\"replies\":[{\"embeddable\":true,\"href\":\"https:\\/\\/freebetting.co.uk\\/wp-json\\/wp\\/v2\\/comments?post=36872\"}],\"version-history\":[{\"href\":\"https:\\/\\/freebetting.co.uk\\/wp-json\\/wp\\/v2\\/posts\\/36872\\/revisions\"}],\"wp:featuredmedia\":[{\"embeddable\":true,\"href\":\"https:\\/\\/freebetting.co.uk\\/wp-json\\/wp\\/v2\\/media\\/36873\"}],\"wp:attachment\":[{\"href\":\"https:\\/\\/freebetting.co.uk\\/wp-json\\/wp\\/v2\\/media?parent=36872\"}],\"wp:term\":[{\"taxonomy\":\"category\",\"embeddable\":true,\"href\":\"https:\\/\\/freebetting.co.uk\\/wp-json\\/wp\\/v2\\/categories?post=36872\"},{\"taxonomy\":\"post_tag\",\"embeddable\":true,\"href\":\"https:\\/\\/freebetting.co.uk\\/wp-json\\/wp\\/v2\\/tags?post=36872\"}],\"curies\":[{\"name\":\"wp\",\"href\":\"https:\\/\\/api.w.org\\/{rel}\",\"templated\":true}]}}]";
        static string test2 = "{\n\t\"bytes\": [1,2,3,4,5,6,7,8,9,10],\n\t\"name\": \"Test.Name\",\"name\": \"Test.Name2\",\"testDate\":\"2019-03-16\",\n\"input\": {\n\t\t\"testField\": \"testValue\"\n\t},\n\t\"output\": null,\n\t\"partialArray\":[{\"testDate2\":\"2018-03-16\"},{\"test\":\"value\"},{\"test\":\"value\"},{\"test\":\"value\"},{\"test\":\"v";
        static string test3 = "{\n\t// This is a comment\n\t\"name\":\"test.name\",\n\t\"input\": {\n\t\t/* This\n\t\tis\n\t\ta\n\t\tmultiline\n\t\tcomment */\n\t\t\"stringProperty\": \"a test string with whitespaces and \r\n a new line\",\n\t\t\"escapedQuote\": \"a test string with an escaped \\\"\"\n\t},\n\t# this is a hash comment with some slashess and hashes ## // ## /* fully commented by the hash at the start */\n\t\"output\": null,\n\t\"pro";
        static string test4 = "{\n\t// This is a comment\n\t\"name\":\"test.name\",\n\t\"input\": {\n\t\t/* This\n\t\tis\n\t\ta\n\t\tmultiline\n\t\tcomment */\n\t\t\"stringProperty\": \"a test string with whitespaces and \r\n a new line\",\n\t\t\"escapedQuote\": \"a test string with an escaped \\\"\"\n\t},\n\t# this is a hash comment with some slashess and hashes ## // ## /* fully commented by the hash at the start */\n\t\"output\": null,}";

        static void Main(string[] args)
        {
            var runner = new TestRunner();
            runner.WriteHeader("NetTools.Serialization.Json TestApplication");

            string minifiedTest2 = null;
            string beautifiedTest2 = null;
            string minifiedTest3 = null;
            string minifiedTest4 = null;

            TestClass populatedTestClass = null;
            object populatedTestClassJson = null;
            Dictionary<string, object> populatedTestClassDic = null;
            TestClass tc3 = null;

            TestList testList = null;
            TestDictionary testDictionary = null;
            Dictionary<string, object> testDictionaryAsObj = null;

            // 1. AddNonSerializedMember & custom [JsonSerializer] on enum dictionary
            runner.Run(
                "AddNonSerializedMember and Custom [JsonSerializer] Enum Dictionary",
                "Registers 'NonSerialized' on DummyClassWithNonSerialized, deserializes mixed-case enum keys into DummyClassWithEnumDictionary, and serializes back omitting the excluded member.",
                log =>
                {
                    Json.AddNonSerializedMember(typeof(DummyClassWithNonSerialized), "NonSerialized");

                    var enumDicObj = Json.FromJson<DummyClassWithEnumDictionary>(
                        "{\"dic\": {\"key6\": \"value1\",\"Key2\": \"value2\",\"KEY4\": \"value3\"}}",
                        includePrivates: true);

                    runner.AssertNotNull(enumDicObj, "Deserialized DummyClassWithEnumDictionary");
                    runner.AssertNotNull(enumDicObj.Dic, "Deserialized Dic property");
                    runner.AssertEqual(3, enumDicObj.Dic.Count, "Dic.Count");
                    runner.AssertEqual("value1", enumDicObj.Dic[DictionaryKeynum.Key6]?.ToString(), "Dic[Key6]");
                    runner.AssertEqual("value2", enumDicObj.Dic[DictionaryKeynum.Key2]?.ToString(), "Dic[Key2]");
                    runner.AssertEqual("value3", enumDicObj.Dic[DictionaryKeynum.Key4]?.ToString(), "Dic[Key4]");

                    var enumDicJson = enumDicObj.ToJson();
                    log($"Serialized JSON: {enumDicJson}");
                    runner.Assert(!string.IsNullOrEmpty(enumDicJson), "Serialized JSON should not be empty.");
                    runner.Assert(
                        enumDicJson.IndexOf("nonSerialized", StringComparison.OrdinalIgnoreCase) < 0,
                        "Serialized JSON should exclude 'NonSerialized' registered via Json.AddNonSerializedMember.");
                });

            // 2. Broken / truncated JSON with [JsonPath]
            runner.Run(
                "Broken/Truncated JSON Deserialization with [JsonPath]",
                "Deserializes truncated BrokenJson.Text into RootObject and maps nested keys[0..3] via [JsonPath] attributes on Row.",
                log =>
                {
                    var rootObject = Json.FromJson<RootObject>(BrokenJson.Text, includePrivates: true);

                    runner.AssertNotNull(rootObject, "RootObject");
                    runner.AssertNotNull(rootObject.Rows, "RootObject.Rows");
                    runner.Assert(rootObject.Rows.Count >= 1, $"Expected at least 1 parsed row, got {rootObject.Rows.Count}.");

                    var row0 = rootObject.Rows[0];
                    log($"Parsed {rootObject.Rows.Count} row(s). Row[0]: Keyword='{row0.Keyword}', Country='{row0.Country}', Device='{row0.Device}', Clicks={row0.Clicks}, Impressions={row0.Impressions}");

                    runner.AssertEqual("travel lodge london", row0.Keyword, "Row[0].Keyword");
                    runner.AssertEqual("https://www.travelodge.co.uk/uk/london/index.html", row0.Url, "Row[0].Url");
                    runner.AssertEqual("aus", row0.Country, "Row[0].Country");
                    runner.AssertEqual("DESKTOP", row0.Device, "Row[0].Device");
                    runner.AssertEqual(62d, row0.Clicks, "Row[0].Clicks");
                    runner.AssertEqual(184d, row0.Impressions, "Row[0].Impressions");
                });

            // 3. IsValidJson validation
            runner.Run(
                "IsValidJson Validation (Valid, Truncated, and Commented JSON)",
                "Validates test1 (valid JSON array), test2 (truncated JSON), test3 (commented + truncated JSON), and test4 (commented JSON with trailing comma).",
                log =>
                {
                    var test1IsJson = test1.IsValidJson(out var reason1);
                    var test2IsJson = test2.IsValidJson(out var reason2);
                    var test3IsJson = test3.IsValidJson(out var reason3);
                    var test4IsJson = test4.IsValidJson(out var reason4);

                    log($"test1 valid={test1IsJson} (reason='{reason1}')");
                    log($"test2 valid={test2IsJson} (reason='{reason2}')");
                    log($"test3 valid={test3IsJson} (reason='{reason3}')");
                    log($"test4 valid={test4IsJson} (reason='{reason4}')");

                    runner.Assert(test1IsJson, $"Expected test1 to be valid JSON, but got error: {reason1}");
                    runner.Assert(!test2IsJson, "Expected truncated test2 to be reported as invalid JSON.");
                    runner.Assert(!test3IsJson, "Expected truncated test3 to be reported as invalid JSON.");
                    runner.Assert(test4IsJson, $"Expected commented test4 with trailing comma to be valid JSON, but got error: {reason4}");
                });

            // 4. Serializing Exception inside LoggingEvent
            runner.Run(
                "Exception Serialization inside LoggingEvent",
                "Catches a FileNotFoundException, embeds it in LoggingEventInput.Arguments, and serializes it with ToJson().",
                log =>
                {
                    string loggingJson = null;

                    try
                    {
                        throw new FileNotFoundException("This is a message");
                    }
                    catch (Exception ex)
                    {
                        var logging = new LoggingEvent()
                        {
                            Input = new LoggingEventInput()
                            {
                                Severity = LoggingEvent.Severity.Error,
                                Arguments = new List<object>()
                                {
                                    ex,
                                    1,
                                    2,
                                    "This is a string"
                                }
                            }
                        };

                        loggingJson = logging.Input.ToJson();
                    }

                    log($"Serialized LoggingEventInput length: {loggingJson?.Length ?? 0}");
                    runner.Assert(!string.IsNullOrEmpty(loggingJson), "Serialized LoggingEventInput should not be empty.");
                    runner.Assert(loggingJson.Contains("FileNotFoundException"), "Serialized JSON should include exception type name.");
                    runner.Assert(loggingJson.Contains("This is a message"), "Serialized JSON should include exception message.");
                    runner.Assert(loggingJson.Contains("This is a string"), "Serialized JSON should include string argument.");
                });

            // 5. Int64 serialization and deserialization
            runner.Run(
                "Int64 (long) Dictionary Round-Trip",
                "Serializes a Dictionary<string, long> containing 64-bit integer values and deserializes into Dictionary<string, object>.",
                log =>
                {
                    var testInt64 = new Dictionary<string, long>()
                    {
                        { "firstValue", 9876543212345L },
                        { "secondValue", 1234567898765L },
                    };

                    var int64Str = Json.ToJson(testInt64);
                    var deserializedInt64 = Json.FromJson<Dictionary<string, object>>(int64Str);

                    log($"JSON: {int64Str}");
                    runner.AssertNotNull(deserializedInt64, "deserializedInt64");
                    runner.AssertEqual(9876543212345L, Convert.ToInt64(deserializedInt64["firstValue"]), "firstValue");
                    runner.AssertEqual(1234567898765L, Convert.ToInt64(deserializedInt64["secondValue"]), "secondValue");
                    runner.Assert(deserializedInt64["firstValue"] is long, $"Expected firstValue to be Int64, got {deserializedInt64["firstValue"]?.GetType().Name}.");
                    runner.Assert(deserializedInt64["secondValue"] is long, $"Expected secondValue to be Int64, got {deserializedInt64["secondValue"]?.GetType().Name}.");
                });

            // 6. MinifyJson and BeautifyJson
            runner.Run(
                "MinifyJson (Comment Stripping) and BeautifyJson",
                "Strips //, /* */, and # comments and whitespace from test3 and test4, and minifies then beautifies test2.",
                log =>
                {
                    minifiedTest3 = Json.MinifyJson(test3);
                    minifiedTest4 = Json.MinifyJson(test4);
                    minifiedTest2 = Json.MinifyJson(test2);
                    beautifiedTest2 = Json.BeautifyJson(minifiedTest2);

                    log($"Minified test3: {minifiedTest3}");
                    log($"Minified test4: {minifiedTest4}");
                    log($"Beautified test2 lines: {beautifiedTest2.Split('\n').Length}");

                    runner.Assert(!minifiedTest3.Contains("This is a comment"), "Minified test3 should strip // comments.");
                    runner.Assert(!minifiedTest3.Contains("multiline"), "Minified test3 should strip /* */ comments.");
                    runner.Assert(!minifiedTest3.Contains("hash comment"), "Minified test3 should strip # comments.");
                    runner.Assert(minifiedTest3.Contains("\"escapedQuote\":\"a test string with an escaped \\\"\""), "Minified test3 should preserve escaped quotes inside strings.");
                    runner.Assert(!minifiedTest4.Contains("This is a comment"), "Minified test4 should strip comments.");
                    runner.Assert(beautifiedTest2.Contains("\n  "), "Beautified test2 should contain newlines and 2-space indentation.");
                });

            // 7. Large JSON array deserialization via null-typed FromJson extension
            runner.Run(
                "Large JSON Array Deserialization via Null-Instance FromJson<List<object>>",
                "Deserializes the large WordPress JSON array (test1) using (null as List<object>).FromJson<List<object>>(test1).",
                log =>
                {
                    var testJson = (null as List<object>).FromJson<List<object>>(test1);

                    runner.AssertNotNull(testJson, "Deserialized test1 list");
                    runner.Assert(testJson.Count > 0, $"Expected non-empty list, got Count={testJson.Count}.");

                    var firstPost = testJson[0] as Dictionary<string, object>;
                    runner.AssertNotNull(firstPost, "First post dictionary");
                    log($"Parsed {testJson.Count} post(s). First post id={firstPost["id"]}, slug='{firstPost["slug"]}'");
                    runner.AssertEqual(37247, Convert.ToInt32(firstPost["id"]), "First post id");
                });

            // 8. DuplicateDictionaryKeys.KeepAll & ToDictionary on broken/commented JSON
            runner.Run(
                "DuplicateDictionaryKeys.KeepAll and ToDictionary on Truncated/Minified JSON",
                "Sets DuplicateDictionaryKeysMode to KeepAll and parses test2 (duplicate 'name' keys), test3 (truncated), and test4 into dictionaries.",
                log =>
                {
                    Json.DuplicateDictionaryKeysMode = Json.DuplicateDictionaryKeys.KeepAll;
                    var testJson2 = (beautifiedTest2 ?? test2).ToDictionary();
                    var testJson3 = (minifiedTest3 ?? Json.MinifyJson(test3)).ToDictionary();
                    var testJson4 = (minifiedTest4 ?? Json.MinifyJson(test4)).ToDictionary();

                    runner.AssertNotNull(testJson2, "testJson2");
                    runner.AssertNotNull(testJson3, "testJson3");
                    runner.AssertNotNull(testJson4, "testJson4");

                    log($"testJson2 keys: {string.Join(", ", testJson2.Keys)}");
                    log($"testJson3 keys: {string.Join(", ", testJson3.Keys)}");
                    log($"testJson4 keys: {string.Join(", ", testJson4.Keys)}");

                    runner.Assert(testJson2.ContainsKey("name"), "testJson2 should contain 'name'.");
                    runner.Assert(testJson2.ContainsKey("name2"), "testJson2 should preserve duplicate key as 'name2' under KeepAll.");
                    runner.AssertEqual("Test.Name", testJson2["name"]?.ToString(), "testJson2['name']");
                    runner.AssertEqual("Test.Name2", testJson2["name2"]?.ToString(), "testJson2['name2']");
                    runner.AssertEqual("test.name", testJson3["name"]?.ToString(), "testJson3['name']");
                    runner.AssertEqual("test.name", testJson4["name"]?.ToString(), "testJson4['name']");
                });

            // 9. DummyEvent deserialization ([JsonName], [JsonPath], byte[], EventName wrapper)
            runner.Run(
                "DummyEvent Deserialization ([JsonName], [JsonPath], byte[], EventName)",
                "Deserializes test2 into DummyEvent using both static Json.FromJson<DummyEvent> and instance dummyEvent.FromJson(test2).",
                log =>
                {
                    string sourceJson = beautifiedTest2 ?? test2;
                    var dummyEvent = Json.FromJson<DummyEvent>(sourceJson);
                    runner.AssertNotNull(dummyEvent, "Static Json.FromJson<DummyEvent>");

                    dummyEvent = dummyEvent.FromJson(sourceJson);
                    runner.AssertNotNull(dummyEvent, "Instance dummyEvent.FromJson");

                    log($"Name='{dummyEvent.Name}', TestDate={dummyEvent.TestDate:yyyy-MM-dd}, TestDate2={dummyEvent.TestDate2:yyyy-MM-dd}, Bytes.Length={dummyEvent.Bytes?.Length ?? 0}");

                    runner.AssertNotNull(dummyEvent.Name, "DummyEvent.Name");
                    runner.AssertEqual("Test.Name2", dummyEvent.Name.ToString(), "DummyEvent.Name");
                    runner.AssertNotNull(dummyEvent.Bytes, "DummyEvent.Bytes");
                    runner.AssertEqual(10, dummyEvent.Bytes.Length, "DummyEvent.Bytes.Length");
                    runner.AssertEqual((byte)1, dummyEvent.Bytes[0], "DummyEvent.Bytes[0]");
                    runner.AssertEqual((byte)10, dummyEvent.Bytes[9], "DummyEvent.Bytes[9]");
                    runner.AssertEqual(new DateTime(2019, 3, 16), dummyEvent.TestDate.Date, "DummyEvent.TestDate");
                    runner.AssertEqual(new DateTime(2018, 3, 16), dummyEvent.TestDate2.Date, "DummyEvent.TestDate2 ([JsonPath])");
                    runner.AssertNotNull(dummyEvent.Input, "DummyEvent.Input");
                    runner.AssertEqual("testValue", dummyEvent.Input["testField"]?.ToString(), "DummyEvent.Input['testField']");
                });

            // 10. AutoCamelCase toggle
            runner.Run(
                "AutoCamelCase Configuration Toggle",
                "Verifies Json.AutoCamelCase toggles enum serialization casing between PascalCase (false) and camelCase (true).",
                log =>
                {
                    Json.AutoCamelCase = false;
                    string pascalEnumJson = TestClass.TestEnum.One.ToJson();
                    Json.AutoCamelCase = true;
                    string camelEnumJson = TestClass.TestEnum.One.ToJson();

                    log($"AutoCamelCase=false -> {pascalEnumJson}; AutoCamelCase=true -> {camelEnumJson}");
                    runner.AssertEqual("\"One\"", pascalEnumJson, "Enum with AutoCamelCase=false");
                    runner.AssertEqual("\"one\"", camelEnumJson, "Enum with AutoCamelCase=true");
                });

            // 11. Populated TestClass serialization, ToDictionary, and recursive lookups
            runner.Run(
                "Populated TestClass ToJson, ToDictionary, and Recursive Lookups",
                "Serializes TestClass with privates/nulls, converts JSON to Dictionary, and queries nested InheritedClass with TryGetValueRecursive and GetValueRecursive.",
                log =>
                {
                    populatedTestClass = TestClass.GetPopulatedTestClass();
                    populatedTestClassJson = populatedTestClass.ToJson(serializeEmptyFields: true, includePrivates: true);

                    string jsonText = populatedTestClassJson?.ToString();
                    log($"Serialized TestClass JSON: {jsonText}");

                    runner.Assert(!string.IsNullOrEmpty(jsonText), "TestClass JSON should not be empty.");
                    runner.Assert(!jsonText.Contains("ignoredInt"), "JsonIgnore property 'IgnoredInt' should not be serialized.");

                    populatedTestClassDic = populatedTestClassJson.ToDictionary();
                    runner.AssertNotNull(populatedTestClassDic, "populatedTestClassDic");

                    var tryGet1 = populatedTestClassDic.TryGetValueRecursive(out KeyValuePair<string, string> testKV, "inheritedClass", 0);
                    var tryGet2 = populatedTestClassDic.TryGetValueRecursive(out DictionaryEntry testDE, "inheritedClass", 0);
                    var get1 = populatedTestClassDic.GetValueRecursive<KeyValuePair<string, string>>(true, "InheritedClass", 0);
                    var get2 = populatedTestClassDic.GetValueRecursive<DictionaryEntry>("inheritedClass", 0);

                    log($"Dictionary Count={populatedTestClassDic.Count}, testKV=[{testKV.Key}={testKV.Value}], testDE=[{testDE.Key}={testDE.Value}]");

                    runner.Assert(tryGet1, "TryGetValueRecursive<KeyValuePair<string, string>> should succeed.");
                    runner.Assert(tryGet2, "TryGetValueRecursive<DictionaryEntry> should succeed.");
                    runner.AssertEqual(testKV.Key, get1.Key, "Case-insensitive GetValueRecursive Key");
                    runner.AssertEqual(testKV.Value, get1.Value, "Case-insensitive GetValueRecursive Value");
                    runner.AssertEqual(testDE.Key, get2.Key, "GetValueRecursive<DictionaryEntry> Key");
                    runner.AssertEqual(testDE.Value, get2.Value, "GetValueRecursive<DictionaryEntry> Value");
                });

            // 12. TestClass deserialization via FromJson and FromDictionary
            runner.Run(
                "TestClass Deserialization via FromJson and FromDictionary",
                "Deserializes populated TestClass JSON via Json.FromJson<TestClass> and dictionary via Json.FromDictionary<TestClass>.",
                log =>
                {
                    runner.AssertNotNull(populatedTestClassJson, "Prerequisite populatedTestClassJson");
                    runner.AssertNotNull(populatedTestClassDic, "Prerequisite populatedTestClassDic");

                    TestClass tc2 = Json.FromJson<TestClass>(populatedTestClassJson.ToString(), includePrivates: true);
                    tc3 = Json.FromDictionary<TestClass>(populatedTestClassDic);

                    runner.AssertNotNull(tc2, "tc2 (FromJson)");
                    runner.AssertNotNull(tc3, "tc3 (FromDictionary)");

                    log($"tc2: E={tc2.E}, S='{tc2.S}', I={tc2.I}, L.Count={tc2.L?.Count ?? 0}, InheritedClass={tc2.InheritedClass?.GetType().Name}");
                    log($"tc3: E={tc3.E}, S='{tc3.S}', I={tc3.I}, L.Count={tc3.L?.Count ?? 0}");

                    runner.AssertEqual(populatedTestClass.E, tc2.E, "tc2.E");
                    runner.AssertEqual(populatedTestClass.S, tc2.S, "tc2.S");
                    runner.AssertEqual(populatedTestClass.I, tc2.I, "tc2.I");
                    runner.AssertEqual(populatedTestClass.G, tc2.G, "tc2.G");
                    runner.AssertNotNull(tc2.L, "tc2.L");
                    runner.AssertEqual(4, tc2.L.Count, "tc2.L.Count");

                    runner.AssertEqual(populatedTestClass.E, tc3.E, "tc3.E");
                    runner.AssertEqual(populatedTestClass.S, tc3.S, "tc3.S");
                    runner.AssertEqual(populatedTestClass.I, tc3.I, "tc3.I");
                    runner.AssertEqual(populatedTestClass.G, tc3.G, "tc3.G");
                    runner.AssertNotNull(tc3.L, "tc3.L");
                    runner.AssertEqual(4, tc3.L.Count, "tc3.L.Count");
                });

            // 13. DynamicJson conversion, dynamic mutation, round-trip, and indexer access
            runner.Run(
                "DynamicJson Conversion, Dynamic Mutation, and Round-Trip",
                "Converts tc3 to DynamicJson via ToDynamic(), assigns nested dynamic properties, serializes back to JSON, and verifies indexer access.",
                log =>
                {
                    runner.AssertNotNull(tc3, "Prerequisite tc3");

                    dynamic d = tc3.ToDynamic();
                    runner.AssertNotNull((object)d, "DynamicJson d");
                    runner.Assert((bool)d.IsObject, "d.IsObject should be true.");

                    d.Dynamic = new Dictionary<string, object>();
                    d.Dynamic.SomeKey = "SomeValue";

                    string dStr = d.ToString();
                    var d2 = dStr.ToDynamic();
                    var lType = d["l"]?.GetType();

                    log($"DynamicJson string: {dStr}");
                    log($"d[\"l\"] type: {lType?.Name ?? "null"}, d2[\"a_dynamic_value\"]: {d2["a_dynamic_value"] ?? "null"}");

                    runner.AssertNotNull(d2, "Round-tripped DynamicJson d2");
                    runner.AssertEqual("SomeValue", ((dynamic)d2).Dynamic.SomeKey?.ToString(), "d2.Dynamic.SomeKey");
                    runner.AssertEqual(typeof(DynamicJson), lType, "d[\"l\"].GetType()");
                });

            // 14. Custom List<string> subclass (TestList) round-trip
            runner.Run(
                "Custom List Subclass (TestList) Round-Trip",
                "Serializes TestList to JSON and deserializes into both List<object> and TestList.",
                log =>
                {
                    testList = new TestList()
                    {
                        "testString1",
                        "testString2"
                    };

                    var tlJson = Json.ToJson(testList);
                    var tList = Json.FromJson<List<object>>(tlJson);
                    testList = Json.FromJson<TestList>(tlJson);

                    log($"JSON: {tlJson}");
                    runner.AssertNotNull(tList, "List<object>");
                    runner.AssertNotNull(testList, "TestList");
                    runner.AssertEqual(2, tList.Count, "List<object>.Count");
                    runner.AssertEqual(2, testList.Count, "TestList.Count");
                    runner.AssertEqual("testString1", testList[0], "TestList[0]");
                    runner.AssertEqual("testString2", testList[1], "TestList[1]");
                });

            // 15. Custom Dictionary<string, string> subclass (TestDictionary) round-trip
            runner.Run(
                "Custom Dictionary Subclass (TestDictionary) Round-Trip",
                "Serializes TestDictionary to JSON and deserializes into both Dictionary<string, object> and TestDictionary.",
                log =>
                {
                    testDictionary = new TestDictionary()
                    {
                        { "testKey1", "testString1" },
                        { "testKey2", "testString2" }
                    };

                    var tdJson = Json.ToJson(testDictionary);
                    testDictionaryAsObj = Json.FromJson<Dictionary<string, object>>(tdJson);
                    testDictionary = Json.FromJson<TestDictionary>(tdJson);

                    log($"JSON: {tdJson}");
                    runner.AssertNotNull(testDictionaryAsObj, "Dictionary<string, object>");
                    runner.AssertNotNull(testDictionary, "TestDictionary");
                    runner.AssertEqual(2, testDictionaryAsObj.Count, "Dictionary<string, object>.Count");
                    runner.AssertEqual(2, testDictionary.Count, "TestDictionary.Count");
                    runner.AssertEqual("testString1", testDictionary["testKey1"], "TestDictionary['testKey1']");
                    runner.AssertEqual("testString2", testDictionary["testKey2"], "TestDictionary['testKey2']");
                });

            // 16. serializeEmptyFields behavior (TestClassNull)
            runner.Run(
                "Null Field Serialization (serializeEmptyFields false vs true)",
                "Serializes TestClassNull with serializeEmptyFields=false (omits nullString) and serializeEmptyFields=true (includes nullString:null).",
                log =>
                {
                    var nullNoValuesTest = new TestClassNull().ToJson(serializeEmptyFields: false);
                    var nullValuesTest = new TestClassNull().ToJson(serializeEmptyFields: true);

                    log($"serializeEmptyFields=false -> {nullNoValuesTest}");
                    log($"serializeEmptyFields=true  -> {nullValuesTest}");

                    runner.Assert(!nullNoValuesTest.Contains("\"nullString\""), "serializeEmptyFields=false should omit nullString.");
                    runner.Assert(nullValuesTest.Contains("\"nullString\":null"), "serializeEmptyFields=true should include \"nullString\":null.");
                });

            // 17. Class without default constructor (TestNoDefaultConstructor)
            runner.Run(
                "Class Without Default Constructor (FromJson and FromDictionary)",
                "Constructs TestNoDefaultConstructor once, then round-trips via FromJson and FromDictionary verifying the non-default constructor is not invoked again.",
                log =>
                {
                    TestNoDefaultConstructor.ConstructorCallCount = 0;
                    var noCtor = new TestNoDefaultConstructor("hello", true, int.MaxValue);
                    var noCtorJson = noCtor.ToJson(serializeEmptyFields: true);
                    var noCtorFromJson = Json.FromJson<TestNoDefaultConstructor>(noCtorJson, includePrivates: true);

                    runner.AssertNotNull(noCtorFromJson, "noCtorFromJson");
                    runner.AssertEqual("hello", noCtorFromJson.S, "noCtorFromJson.S");
                    runner.AssertEqual(true, noCtorFromJson.B, "noCtorFromJson.B");
                    runner.AssertEqual(int.MaxValue, noCtorFromJson.I, "noCtorFromJson.I");

                    var noCtorDic = noCtor.ToJson().ToDictionary(includePrivates: true);
                    noCtorDic.Add("str", "hello hello hello hello");
                    var noCtorFromDic = Json.FromDictionary<TestNoDefaultConstructor>(noCtorDic, includePrivates: true);

                    runner.AssertNotNull(noCtorFromDic, "noCtorFromDic");
                    runner.AssertEqual("hello", noCtorFromDic.S, "noCtorFromDic.S");
                    runner.AssertEqual(true, noCtorFromDic.B, "noCtorFromDic.B");
                    runner.AssertEqual(int.MaxValue, noCtorFromDic.I, "noCtorFromDic.I");

                    log($"Constructor calls={TestNoDefaultConstructor.ConstructorCallCount}, FromJson.S='{noCtorFromJson.S}', FromDic.S='{noCtorFromDic.S}'");
                    runner.AssertEqual(1, TestNoDefaultConstructor.ConstructorCallCount, "Non-default constructor invocation count");
                });

            // 18. Private struct field serialization (TestContainingRectangle)
            runner.Run(
                "Private Struct Field Serialization (TestContainingRectangle)",
                "Calls Json.ToDictionary on TestContainingRectangle with includePrivates=false and includePrivates=true.",
                log =>
                {
                    var rect = new TestContainingRectangle();
                    var rectDicPublicOnly = Json.ToDictionary(rect, includePrivates: false);
                    var rectDicWithPrivates = Json.ToDictionary(rect, includePrivates: true);

                    log($"includePrivates=false count={rectDicPublicOnly?.Count ?? -1}, includePrivates=true count={rectDicWithPrivates?.Count ?? -1}");

                    runner.AssertNotNull(rectDicPublicOnly, "rectDicPublicOnly");
                    runner.AssertNotNull(rectDicWithPrivates, "rectDicWithPrivates");
                    runner.AssertEqual(0, rectDicPublicOnly.Count, "Public-only dictionary count");
                    runner.Assert(rectDicWithPrivates.ContainsKey("clip"), "Dictionary with privates should contain 'clip'.");
                });

            // 19. SortedDictionary<DateTime, int> serialization & beautification
            runner.Run(
                "SortedDictionary<DateTime, int> Serialization and Beautification",
                "Serializes a SortedDictionary<DateTime, int> (using DateTimeSerializer for keys) and formats it with BeautifyJson().",
                log =>
                {
                    var sorted = new SortedDictionary<DateTime, int>()
                    {
                        { new DateTime(), 12345 },
                        { DateTime.Now, 23456 },
                        { DateTime.UtcNow, -34567 },
                        { DateTime.MaxValue, int.MaxValue },
                    };

                    var sortedJson = sorted.ToJson().BeautifyJson();
                    log($"Beautified SortedDictionary JSON length: {sortedJson.Length}");

                    runner.Assert(sortedJson.IsValidJson(out var error), $"Beautified SortedDictionary JSON should be valid, got: {error}");
                    runner.Assert(sortedJson.Contains("12345"), "JSON should contain 12345.");
                    runner.Assert(sortedJson.Contains("23456"), "JSON should contain 23456.");
                    runner.Assert(sortedJson.Contains("-34567"), "JSON should contain -34567.");
                    runner.Assert(sortedJson.Contains(int.MaxValue.ToString()), "JSON should contain int.MaxValue.");
                });

            // 20. Deeply nested GetValueRecursive, TryGetValueRecursive, and string.ToList()
            runner.Run(
                "Deeply Nested Recursive Lookups and string.ToList()",
                "Queries TestList, Dictionary<string, object>, and deeply nested mixed Dictionary/List structures via GetValueRecursive/TryGetValueRecursive, and parses a JSON array with ToList().",
                log =>
                {
                    var nestedValueTest = new Dictionary<string, object>()
                    {
                        {
                            "element1", new List<object>()
                            {
                                new Dictionary<string, object>()
                                {
                                    { "element2", "element2Value" }
                                }
                            }
                        },
                        {
                            "element3", new List<object>()
                            {
                                new List<object>()
                                {
                                    new List<object>()
                                    {
                                        new Dictionary<string, object>()
                                        {
                                            { "element4", "element4Value" }
                                        }
                                    },
                                    new List<object>()
                                    {
                                        new Dictionary<string, object>()
                                        {
                                            { "element5", "element5Value" }
                                        }
                                    }
                                },
                            }
                        }
                    };

                    var tlVal = (testList ?? new TestList { "testString1", "testString2" }).GetValueRecursive(null as string, 0);
                    var tdVal = (testDictionaryAsObj ?? new Dictionary<string, object> { { "testKey1", "testString1" } }).GetValueRecursive(null as string, "testKey1");
                    var nestedVal1 = nestedValueTest.GetValueRecursive(null as string, "element1", 0, "element2");
                    var tryFound = nestedValueTest.TryGetValueRecursive<string>(out var tryVal, "element3", 0, 1, 0, "element5");
                    var nestedVal2 = nestedValueTest.GetValueRecursive(null as string, "element3", 0, 1, 0, "element5");
                    var toListTest = "[{\"testString\":\"testValue\", \"testInt\":1}, {\"testString\":\"testValue2\", \"testInt\":2}]".ToList();

                    log($"tl[0]='{tlVal}', td['testKey1']='{tdVal}', nested1='{nestedVal1}', nested2='{nestedVal2}', toList.Count={toListTest?.Count ?? -1}");

                    runner.AssertEqual("testString1", tlVal, "TestList.GetValueRecursive(0)");
                    runner.AssertEqual("testString1", tdVal, "Dictionary.GetValueRecursive('testKey1')");
                    runner.AssertEqual("element2Value", nestedVal1, "nestedValueTest['element1'][0]['element2']");
                    runner.Assert(tryFound, "TryGetValueRecursive for element5 should return true.");
                    runner.AssertEqual("element5Value", tryVal, "TryGetValueRecursive element5 value");
                    runner.AssertEqual("element5Value", nestedVal2, "GetValueRecursive element5 value");
                    runner.AssertNotNull(toListTest, "string.ToList() result");
                    runner.AssertEqual(2, toListTest.Count, "string.ToList().Count");
                });

            runner.WriteSummary();
            Environment.ExitCode = runner.FailedCount == 0 ? 0 : 1;

            if (!Console.IsInputRedirected)
            {
                TestRunner.WriteLine("Press a key to exit...", ConsoleColor.DarkGray);
                Console.ReadKey();
            }
        }
    }
}
