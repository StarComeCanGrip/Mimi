package {
 import flash.display.*;
 import flash.events.*;
 import flash.external.ExternalInterface;
 import flash.net.*;
 import flash.system.*;
 import flash.text.*;
 import flash.utils.*;

 // Native MovieClip events drive action boundaries. Recorded timestamps only delay idle playback.
 public class AngelMainRelease extends Sprite {
  private var plan:Object;
  private var files:Array;
  private var fileIndex:int=0;
  private var loaders:Array=[];
  private var resources:Object={};
  private var pets:Array=[null,null];
  private var active:Array=[0,0];
  private var effects:Sprite=new Sprite();
  private var petLayer:Sprite=new Sprite();
  private var portraitIcons:Array=[];
  private var uiIcons:Array=[];
  private var buffLayers:Array=[];
  private var hpTexts:Array=[];
  private var interfaceLayer:Object;
  private var skillBar:Object;
  private var status:String="loading plan";
  private var origin:int;
  private var eventIndex:int=0;
  private var round:int=0;
  private var pending:Object={};
  private var supplementalAffects:Array=[];
  private var result:int=0;
  private var nextWaitId:int=0;
  private var lastEventAt:int=0;
  private var completedAt:int=-1;
  private var started:Boolean=false;
  private var floatLayer:Object;
  private var currentWeather:int=0;
  private var weatherDisplay:DisplayObject;
  private var hpFrames:Array=[-1,-1];
  private var audit:Array=[];
  private var logLines:Array=[];
  private var phase:String="";
  private var prompt:Object;
  private var controls:DisplayObject;
  private var logBox:Sprite;
  private var roundWaitDue:Boolean=false;
  private var roundOpen:Boolean=false;

  public function AngelMainRelease() {
   super();
   if(stage) initialize(); else addEventListener(Event.ADDED_TO_STAGE,initialize);
  }
  private function initialize(event:Event=null):void {
   stage.align="TL";stage.scaleMode="noScale";stage.frameRate=24;
   // Export has no pointer interaction; avoid testing every animated shape for mouse hits.
   mouseEnabled=false;mouseChildren=false;stage.mouseChildren=false;
   ExternalInterface.addCallback("probeStatus",getStatus);
   ExternalInterface.addCallback("probeStart",startPlayback);
   ExternalInterface.addCallback("probeReport",getReport);
   graphics.beginFill(0xA8A59B);graphics.drawRect(0,0,960,560);graphics.endFill();
   addChild(petLayer);addChild(effects);
   var loader:URLLoader=new URLLoader();
   loader.addEventListener(Event.COMPLETE,function(e:Event):void {
    try { status="parsing plan";plan=JSON.parse(e.target.data);
    files=[{file:"AngelClientLibs-decoded.swf"},{file:"AngelProtocal.swf"},{file:"CombatPluginLib.swf"},{file:"EffectPluginLib.swf"}].concat(plan.assets);
    if(loaderInfo.parameters.fastRender=="1") {
     for each(var asset:Object in files)if(asset.key=="background")asset.file="background-fast.png";
     files.push({file:"controls-fast.png",key:"controls"});
    }
    loadNext(); } catch(error:Error) {status="Error: plan "+error;}
   });
   loader.addEventListener(IOErrorEvent.IO_ERROR,failed);
   loader.load(new URLRequest("native-plan-v2.json?v=1"));
  }
  private function getStatus():String {return status;}
  private function getReport():String {return JSON.stringify({status:status,events:eventIndex,total:plan.events.length,round:round,elapsed:getTimer()-origin,active:active,teams:plan.teams,audit:audit});}
  private function startPlayback():String {
   origin=getTimer();started=true;status="playing";return status;
  }
  private function failed(event:ErrorEvent):void {status="Error: "+event.text;}
  private function make(name:String):Object {
   var type:Class=getDefinitionByName(name) as Class;return new type();
  }
  private function loadNext():void {
   if(fileIndex==files.length) {buildScene();return;}
   if(fileIndex==4) {
    for(var i:int=4;i<files.length;i++)loadAsset(files[i]);
    return;
   }
   var loader:Loader=new Loader();loaders.push(loader);
   loader.contentLoaderInfo.addEventListener(Event.COMPLETE,loaded);
   loader.contentLoaderInfo.addEventListener(IOErrorEvent.IO_ERROR,failed);
   loader.contentLoaderInfo.uncaughtErrorEvents.addEventListener(UncaughtErrorEvent.UNCAUGHT_ERROR,function(e:UncaughtErrorEvent):void {status="Error: "+e.error;e.preventDefault();});
   var domain:ApplicationDomain=fileIndex<4?ApplicationDomain.currentDomain:new ApplicationDomain(ApplicationDomain.currentDomain);
   loader.load(new URLRequest(files[fileIndex].file),new LoaderContext(false,domain));
  }
  private function loadAsset(asset:Object):void {
   var loader:Loader=new Loader();loaders.push(loader);
   loader.contentLoaderInfo.addEventListener(IOErrorEvent.IO_ERROR,failed);
   loader.contentLoaderInfo.uncaughtErrorEvents.addEventListener(UncaughtErrorEvent.UNCAUGHT_ERROR,function(e:UncaughtErrorEvent):void {status="Error: "+e.error;e.preventDefault();});
   loader.contentLoaderInfo.addEventListener(Event.COMPLETE,function(event:Event):void {
    try {
     resources[asset.key]=asset.symbol?event.target.applicationDomain.getDefinition(asset.symbol):event.target.content;
     // Keep the exported class, not the asset file's unused root timeline.
     if(asset.symbol && loaderInfo.parameters.fastRender=="1")loader.unloadAndStop(false);
     if(asset.key.indexOf("weather")==0) {event.target.content.width=60;event.target.content.height=60;}
     fileIndex++;status="loaded "+fileIndex+"/"+files.length;
     if(fileIndex==files.length)buildScene();
    } catch(error:Error) {status="Error loading "+asset.key+": "+error;}
   });
   loader.load(new URLRequest(asset.file),new LoaderContext(false,new ApplicationDomain(ApplicationDomain.currentDomain)));
  }
  private function loaded(event:Event):void {
   try {
    if(loaderInfo.parameters.fastRender=="1")LoaderInfo(event.target).loader.unloadAndStop(false);
    fileIndex++;status="loaded "+fileIndex+"/"+files.length;loadNext();
   } catch(error:Error) {status="Error loading "+fileIndex+": "+error;}
  }
  private function freeze(container:DisplayObjectContainer):void {
   if(container is MovieClip)MovieClip(container).stop();
   for(var i:int=0;i<container.numChildren;i++) {
    var child:DisplayObject=container.getChildAt(i);
    if(child is DisplayObjectContainer)freeze(DisplayObjectContainer(child));
    if(child is TextField)TextField(child).text="";
   }
  }
  private function buildScene():void {
   // AngelUISystem normally registers this font before combat UI creates bitmap text.
   var fontBase:Class=getDefinitionByName("BitmapFont.font.v9.FontBase") as Class;
   var fontCenter:Class=getDefinitionByName("BitmapFont.font.v9.FontCenter") as Class;
   fontCenter.regFont(fontBase.createFont(make("BitmapFont.res.DFPHaiBaoW12_ByteArray"),make("BitmapFont.res.DFPHaiBaoW12_BitmapData")),"DFPHaiBaoW12.MDF");
   var bitmapText:Class=getDefinitionByName("BitmapFont.util.TextFieldToBitmap") as Class;
   // background-fast.png already has VideoStage's dimming (brightness 100, contrast -71, then -70 offset).
   if(loaderInfo.parameters.fastRender=="1")addChildAt(new Bitmap(Bitmap(resources.background).bitmapData),0);
   else {
    var stageClass:Class=getDefinitionByName("com.QQ.angel.plugs.Combat.video.ui.VideoStage") as Class;
    var nativeStage:Object=new stageClass(new Sprite());nativeStage.setBG(Bitmap(resources.background).bitmapData.clone());addChildAt(nativeStage.getTarget(),0);
   }
   interfaceLayer=make("com.QQ.angel.plugs.combatSys.video.ui.ScreenUI");
   freeze(interfaceLayer);addChild(interfaceLayer);
   for(var side:int=0;side<2;side++) {
    var info:Object=interfaceLayer["playerInfo_"+(side+1)];
    var portrait:Bitmap=new Bitmap();portrait.smoothing=true;
    portrait.scaleX=-1.2;portrait.scaleY=1.2;portrait.x=78;portrait.y=2;
    info.c.addChild(portrait);portrait.mask=info.maskMc;portraitIcons.push(portrait);
    info.avatarMc.visible=false;
    var buffs:Sprite=new Sprite();buffs.y=37;info.addChild(buffs);buffLayers.push(buffs);
    var hpText:Object=bitmapText.replace(interfaceLayer["hp_"+(side+1)+"_txt"],true);
    // Clearing the embedded HTML field removes its run format in Ruffle; restore symbol 332's format.
    var format:Object=hpText.defaultTextFormat;format.size=15;format.color=0xFFFFFF;format.align="center";format.letterSpacing=4;
    hpText.defaultTextFormat=format;hpTexts.push(hpText);
   }
   for each(var name:String in ["propertTip","winfoTips","equipBar1","equipBar2","overTips1","overTips2","spInfo_1","spInfo_2","roundMC","weatherRoundCount","weaterC","star_1","star_2","scroll_Bar","fightMsgBg"])interfaceLayer[name].visible=false;
   interfaceLayer.combat_info_txt.visible=false;
   // Hidden tooltips still receive native timeline updates while attached to the stage.
   for each(name in ["propertTip","winfoTips","equipBar1","equipBar2","overTips1","overTips2","spInfo_1","spInfo_2","star_1","star_2","scroll_Bar","fightMsgBg","combat_info_txt"])
    interfaceLayer.removeChild(interfaceLayer[name]);
   // ScreenUILogic default: compact log box open, expanded log closed.
   interfaceLayer.btnShow.gotoAndStop(1);
   prompt=new (getDefinitionByName("com.QQ.angel.plugs.Combat.video.ui.PromptTxtLogic") as Class)(interfaceLayer);
   skillBar=make("com.QQ.angel.plugs.combatSys.controlBar.controlcontent.contents.attack.AttackContentUI");
   freeze(skillBar);skillBar.y=455;addChild(skillBar);
   if(loaderInfo.parameters.fastRender=="1") {
    for(var slot:int=0;slot<4;slot++) {
     var cell:Object=skillBar["cell"+slot];
     for each(var unused:String in ["emptyBG","mouseDownBG","highlightBG","tooltipBG"])cell.removeChild(cell[unused]);
    }
   }
   if(loaderInfo.parameters.fastRender=="1") {
    var controls:Bitmap=new Bitmap(Bitmap(resources.controls).bitmapData);
    // Native origin (795,394) + sprite bounds (-792.1,-9.6) - JPEXS filter padding (15,15).
    controls.x=-12.1;controls.y=369.4;addChildAt(controls,getChildIndex(skillBar));this.controls=controls;
   } else {
    var buttons:DisplayObjectContainer=make("com.QQ.angel.plugs.combatSys.controlBar.controlbutton.ControlButtonPanelUI") as DisplayObjectContainer;
    freeze(buttons);buttons.x=795;buttons.y=394;addChildAt(buttons,getChildIndex(skillBar));this.controls=buttons;
   }
   // In the battle the compact log box covers the control bar's left slot.
   var logBox:Sprite=new Sprite();addChild(logBox);
   for each(name in ["fightMsgMc","btnShow"])logBox.addChild(interfaceLayer[name]);
   controls.parent.addChild(logBox);this.logBox=logBox;
   floatLayer=make("com.QQ.angel.plugs.Combat.video.ui.EffectsLayer");floatLayer.y=20;addChildAt(floatLayer,getChildIndex(interfaceLayer));
   showUI(false);
   if(loaderInfo.parameters.fastRender=="1") {
    // Ruffle still traverses disabled mouse children. A transparent top hit area ends that traversal.
    var pointerShield:Sprite=new Sprite();
    pointerShield.graphics.beginFill(0,0);pointerShield.graphics.drawRect(-10,-10,980,580);pointerShield.graphics.endFill();
    addChild(pointerShield);
   }
   status="ready";
   addEventListener(Event.ENTER_FRAME,tick);
  }
  private function tick(event:Event):void {
   if(!started || status.indexOf("Error:")==0)return;
   try {
    var now:int=getTimer();
    if(hasPending()) {
     if(now-lastEventAt>30000)throw new Error("Animation did not finish: "+JSON.stringify(pending));
     return;
    }
    // Native converters play each additional affect after the preceding segment finishes.
    if(supplementalAffects.length>0) {
     var segment:Object=supplementalAffects.shift();
     floatLayer.deleteAllNm();
     applyAffect(segment.item,segment.affect);
     return;
    }
    // SCombatMovieEndState: after a round's movie, show the next round, countdown and log separator.
    if(roundWaitDue) {
     roundWaitDue=false;roundOpen=true;
     prompt.showTxt("等对方中...");prompt.showCountDown(10);
     showRound(round+1);
     var separator:String="————第"+(round+1)+"回合————";
     if(interfaceLayer.combat_info_txt.htmlText.indexOf(separator)<0)log(separator);
     return;
    }
    if(eventIndex<plan.events.length) {
     if(plan.events[eventIndex].time>now-origin)return;
     var item:Object=plan.events[eventIndex++];lastEventAt=now;
     audit.push({event:eventIndex,at:now-origin,kind:item.kind,round:item.round});
     if(item.kind=="state")applyState(item.state);else playAttack(item);
     return;
    }
    if(completedAt<0) {completedAt=now;prompt.hidden();showResult();}
    if(now-completedAt>=4000) {
     status="complete "+eventIndex+"/"+plan.events.length;
     if(loaderInfo.parameters.fastRender=="1")ExternalInterface.call("nativeReplayStatus",status);
     removeEventListener(Event.ENTER_FRAME,tick);
    }
   } catch(error:Error) {status="Error: event "+eventIndex+" "+phase+" "+error;if(loaderInfo.parameters.fastRender=="1")ExternalInterface.call("nativeReplayStatus",status);}
  }
  private function hasPending():Boolean {
   for(var key:String in pending)return true;
   return false;
  }
  // Subscribe before changing a label: some native clips dispatch on their first frame.
  private function waitFor(clip:MovieClip,eventName:String,done:Function):void {
   var id:int=++nextWaitId;pending[id]=eventName;
   var handler:Function=function(event:Event):void {
    clip.removeEventListener(eventName,handler);
    delete pending[id];lastEventAt=getTimer();
    audit.push({event:eventIndex,at:getTimer()-origin,nativeEvent:eventName});
    try {done();} catch(error:Error) {status="Error: "+eventName+" "+error;}
   };
   clip.addEventListener(eventName,handler);
  }
  private function place(key:String,side:int,layer:Sprite):MovieClip {
   var clipClass:Class=resources[key] as Class;
   var clip:MovieClip=new clipClass();clip.stop();
   clip.scaleX=side==0?-1:1;clip.x=side==0?960:0;clip.y=20;
   layer.addChild(clip);return clip;
  }
  private function selectPet(side:int,index:int,animate:Boolean=true):void {
   phase="select pet "+side+"/"+index;
   if(active[side]==index)return;
   var previous:MovieClip=pets[side];
   var alive:Boolean=active[side]!=0 && plan.teams[side][active[side]-1].hp>0;
   var data:Object=plan.teams[side][index-1];
   active[side]=index;
   var enter:Function=function():void {
    if(previous)petLayer.removeChild(previous);
    var ball:MovieClip=place("ball",side,effects);
    waitFor(ball,"EBALL_END",function():void {
     effects.removeChild(ball);ball.stop();
     var pet:MovieClip=place(data.model,side,petLayer);pets[side]=pet;
     waitFor(pet,"STB_END",function():void {pet.gotoAndStop("IDLE");});
     pet.gotoAndStop("STB");refreshUI();
    });
    ball.gotoAndStop("BALL_APPEAR2");
   };
   if(!previous || !alive || previous.currentLabel=="BLANK") {enter();return;}
   var ball:MovieClip=place("ball",side,effects);
   var remaining:int=2;
   var received:Function=function():void {
    remaining--;
    if(remaining==0) {ball.stop();effects.removeChild(ball);enter();}
   };
   waitFor(ball,"EBALL_END",received);
   waitFor(previous,"BTS_END",function():void {previous.gotoAndStop("BLANK");received();});
   ball.gotoAndStop("BALL_RECIEVE");previous.gotoAndStop("BTS");
  }
  private function showUI(visible:Boolean):void {
   interfaceLayer.visible=visible;skillBar.visible=visible;controls.visible=visible;logBox.visible=visible;
  }
  // ActionSegment.getText appends to the full log; ScreenUILogic.getCombatInfoTxt shows its last two rounds.
  private function log(html:String):void {
   var full:TextField=interfaceLayer.combat_info_txt;full.htmlText=full.htmlText+html;
   var text:String=full.htmlText;var rounds:Array=text.split("回合————");var marks:Array=text.split("————第");
   var current:int=int(marks[marks.length-1].split("回合————")[0]);
   var shown:TextField=interfaceLayer.fightMsgMc.combat_info_txt;
   shown.htmlText=current>1?"————第"+(current-1)+"回合————\n"+rounds[rounds.length-2].split("————第")[0]+"\n————第"+current+"回合————\n"+rounds[rounds.length-1]:"————第"+current+"回合————\n"+rounds[rounds.length-1];
   shown.scrollV=shown.maxScrollV;
  }
  private function petName(side:int):String {
   return "<font color='"+(side==0?"#A9D367":"#A37EF8")+"'>【"+plan.teams[side][active[side]-1].name+"】</font>";
  }
  // VideoScreen.setLoading + ActionStartSegment: PK loading panel, then both pets APPEAR with the UI hidden.
  private function openBattle(state:Object):void {
   phase="opening";
   var panel:MovieClip=make("com.QQ.angel.plugs.combatSys.video.ui.PkLoadingResUI") as MovieClip;
   var bitmapText:Class=getDefinitionByName("BitmapFont.util.TextFieldToBitmap") as Class;
   for(var side:int=0;side<2;side++) {
    var n:int=side+1;var info:Object=panel[side==0?"avatarLeft":"avatarRight"];
    info["iconMc_"+n].nameTxt.text=plan.names[side];
    bitmapText.replace(info["load_"+n+"_txt"],true).text="100%";
    info["player_"+n+"_bar"].gotoAndStop(100);
    for(var k:int=0;k<6;k++)info["spirit_"+n+"_"+k].gotoAndStop(k>=plan.teams[side].length?"null":plan.teams[side][k].hp>0?"normal":"empty");
   }
   addChildAt(panel,getChildIndex(petLayer));
   var id:int=++nextWaitId;pending[id]="PK_LOADING";
   var waitPanel:Function=function(event:Event):void {
    // PkLoadingResUI stops itself on frame 121.
    if(panel.currentFrame<121)return;
    panel.removeEventListener(Event.ENTER_FRAME,waitPanel);removeChild(panel);delete pending[id];lastEventAt=getTimer();
    var remaining:int=2;
    for(var s:int=0;s<2;s++) {
     active[s]=s==0?state.myActive:state.rivalActive;
     var pet:MovieClip=place(plan.teams[s][active[s]-1].model,s,petLayer);pets[s]=pet;
     appear(pet,function():void {
      remaining--;
      if(remaining>0)return;
      showUI(true);refreshUI();
      log("<font color='#FF5644'>【"+plan.names[0]+"】</font>召唤了"+petName(0)+"!");
      roundWaitDue=true;
     });
    }
   };
   panel.addEventListener(Event.ENTER_FRAME,waitPanel);
   panel.gotoAndPlay(1);
  }
  private function appear(pet:MovieClip,done:Function):void {
   waitFor(pet,"APPEAR_END",function():void {pet.gotoAndStop("IDLE");done();});
   pet.gotoAndStop("APPEAR");
  }
  private function applyState(state:Object):void {
   phase="apply state";
   round=state.round;
   result=state.finished;
   if(!state.finished && state.cmd==720900)roundWaitDue=true;
   for(var side:int=0;side<2;side++) {
    var values:Array=side==0?state.my:state.rival;
    for each(var value:Object in values) {
     var pet:Object=plan.teams[side][value.index-1];pet.hp=value.hp;pet.maxHp=value.maxHp;
     for(var i:int=0;i<4;i++)pet.skills[i].pp=value.pps[i];
     pet.buffs=value.buffs;pet.stages=value.stages;
     pet.flags=[];
     if(value.shield)pet.flags.push(14);
     if(value.healing!==null && value.healing>0)pet.flags.push(value.healing>=100?21:15);
     if(value.locked)pet.flags.push(16);
     if(value.immune)pet.flags.push(17);
     if(value.debuff)pet.flags.push(18);
     if(value.extraPp)pet.flags.push(19);
     if(value.expel)pet.flags.push(20);
    }
    if(pets[0])selectPet(side,side==0?state.myActive:state.rivalActive,true);
   }
   showWeather(state.weather,state.weatherLeft);
   if(!pets[0]) {openBattle(state);return;}
   refreshUI();
  }
  private function refreshUI():void {
   phase="refresh UI";
   for each(var oldIcon:Bitmap in uiIcons)oldIcon.parent.removeChild(oldIcon);
   uiIcons=[];
   for(var side:int=0;side<2;side++) {
    if(active[side]==0)continue;
    var pet:Object=plan.teams[side][active[side]-1];var n:int=side+1;
    interfaceLayer["name_"+n+"_txt"].text=pet.name;
    interfaceLayer["level_"+n+"_txt"].text=String(pet.level);
    hpTexts[side].text=pet.hp+"/"+pet.maxHp;
    interfaceLayer["intimacy_"+n+"_txt"].text="";
    interfaceLayer["intimacy"+n].visible=false;
    var info:Object=interfaceLayer["playerInfo_"+n];
    phase="hp bars "+side;
    var hpFrame:int=Math.max(1,100-Math.round(100*pet.hp/pet.maxHp));
    if(hpFrames[side]!=hpFrame) {
     info.barBgRed.visible=hpFrames[side]>=0 && hpFrame>hpFrames[side];
     info.barBgGreen.visible=hpFrames[side]>=0 && hpFrame<hpFrames[side];
     tweenBar(info.bar,hpFrame,0.3);
     tweenBar(info.barBgRed,hpFrame,0.6);
     tweenBar(info.barBgGreen,hpFrame,0.3);hpFrames[side]=hpFrame;
    }
    for(var k:int=0;k<4;k++)info["pp"+k].visible=false;
    phase="property icons "+side;
    for(var feature:int=0;feature<2;feature++) {
     var propertySlot:DisplayObjectContainer=info["propertyIcon"+feature];
     propertySlot.visible=feature<pet.features.length;
     if(propertySlot.visible)drawIcon(propertySlot,pet.features[feature],1,1,25);
    }
    var marks:Array=[];
    for each(var buff:int in pet.buffs.concat(pet.flags))if(marks.indexOf(buff)<0)marks.push(buff);
    for(var stat:int=0;stat<8;stat++)
     if(stat==7?pet.stages[stat]>1:pet.stages[stat]!=0)marks.push(99-stat);
    // PlayerInfoUILogic uses 20 slots, with the eleventh icon starting the second row.
    for(var mark:int=0;mark<Math.min(20,marks.length);mark++) {
     var position:int=mark+1;var row:int=int(position/11);
     drawIcon(buffLayers[side],100+marks[mark],row>0?119+(position%11)*27:62+position*27,8+row*27,24);
    }
    portraitIcons[side].bitmapData=Bitmap(resources[pet.icon]).bitmapData;
    for(k=0;k<6;k++)interfaceLayer["spirit_"+n+"_"+k].gotoAndStop(k>=plan.teams[side].length?"null":k+1==active[side]?"now":plan.teams[side][k].hp>0?"normal":"empty");
   }
   if(active[0]==0)return;
   var mine:Object=plan.teams[0][active[0]-1];
   phase="skill bar";
   for(var slot:int=0;slot<4;slot++) {
    var skill:Object=mine.skills[slot];var cell:Object=skillBar["cell"+slot];
    drawIcon(cell,skill.property,9,10,38);
    cell.skillNameText.text=skill.name;cell.powerText.text=skill.power;cell.speedText.text=skill.speed;
    cell.ppText.text=skill.pp===null?"?":skill.pp+"/"+skill.maxPp;
    cell.damageMC.gotoAndStop(skill.damageType);cell.normalBG.visible=true;cell.emptyBG.visible=false;cell.mouseDownBG.visible=false;cell.highlightBG.visible=false;cell.tooltipBG.visible=false;
    cell.staticStuffs.ppMC.gotoAndStop(skill.pp===null?1:Math.max(1,100-Math.round(100*skill.pp/skill.maxPp)));
   }
  }
  private function drawIcon(parent:DisplayObjectContainer,id:int,x:Number,y:Number,size:int):void {
   var iconClass:Class=getDefinitionByName("com.QQ.angel.combat.icon.ICON_"+id) as Class;
   var bitmap:Bitmap=new Bitmap(new iconClass(0,0));bitmap.smoothing=true;
   bitmap.x=x;bitmap.y=y;bitmap.width=size;bitmap.height=size;parent.addChild(bitmap);uiIcons.push(bitmap);
  }
  private function tweenBar(clip:MovieClip,target:int,seconds:Number):void {
   var from:int=clip.currentFrame;var start:int=getTimer();
   var advance:Function=function(event:Event):void {
    var progress:Number=Math.min(1,(getTimer()-start)/(seconds*1000));
    clip.gotoAndStop(int(from+(target-from)*progress));
    if(progress==1)clip.removeEventListener(Event.ENTER_FRAME,advance);
   };
   clip.addEventListener(Event.ENTER_FRAME,advance);
  }
  private function showWeather(id:int,left:int):void {
   phase="weather "+id;
   if(currentWeather!=id) {
    if(weatherDisplay)interfaceLayer.weaterC.removeChild(weatherDisplay);
    weatherDisplay=null;currentWeather=id;
    // Weathers without an official animation file have no icon, as in WeatherUILogic.
    if(id!=0 && id!=100 && resources["weather"+id]) {
     weatherDisplay=resources["weather"+id] as DisplayObject;
     weatherDisplay.x=interfaceLayer.weather_txt.x;weatherDisplay.y=interfaceLayer.weather_txt.y;
     interfaceLayer.weaterC.addChild(weatherDisplay);
    }
   }
   interfaceLayer.weaterC.visible=weatherDisplay!=null && left>0;
   interfaceLayer.weather_txt.text="";
   interfaceLayer.weatherRoundCount.visible=left>0;
   if(left>0)interfaceLayer.weatherRoundCount.gotoAndStop(Math.min(8,left));
  }
  private function showRound(value:int):void {
   var digits:String=String(value);
   for(var i:int=0;i<3;i++) {
    var number:int=i<digits.length?int(digits.charAt(i)):11;
    interfaceLayer.roundMC.roundMC2["num"+i].gotoAndStop(number==0?10:number);
   }
   interfaceLayer.roundMC.visible=true;interfaceLayer.roundMC.gotoAndPlay(2);
  }
  private function react(side:int,label:String):void {
   var pet:MovieClip=pets[side];
   audit.push({event:eventIndex,reaction:label,side:side});
   waitFor(pet,label+"_END",function():void {pet.gotoAndStop(label=="DEAD"?"BLANK":"IDLE");});
   pet.gotoAndStop(label);
  }
  private function commitHp(affect:Object):void {
   var side:int=affect.Id==plan.uids[0]?0:1;
   if(affect.HasAllHp) {
    for(var i:int=0;i<Math.min(affect.AllSpiritsHp.length,plan.teams[side].length);i++)plan.teams[side][i].hp=affect.AllSpiritsHp[i];
   } else if(affect.HpVar.HitTimes || affect.HpVar.HpV || affect.HpVar.HpLeft) {
    plan.teams[side][affect.Index-1].hp=affect.HpVar.HpLeft;
    audit.push({event:eventIndex,hpTarget:side,index:affect.Index,hp:affect.HpVar.HpLeft,delta:affect.HpVar.HpV});
   }
   refreshUI();
  }
  private function applyAffect(item:Object,affect:Object,multipleHits:Boolean=false,commit:Boolean=true,selfDamage:Boolean=false):void {
   if(commit)commitHp(affect);
   if(affect.HasAllHp)return;
   var side:int=affect.Id==plan.uids[0]?0:1;
   var hp:Object=affect.HpVar;
   if(hp.HpV==0)return;
   var critical:Boolean=item.attack.IsShaut && !selfDamage;
   var miss:Boolean=item.attack.IsMiss && !selfDamage && hp.HpV<0 && hp.HpLeft>0;
   if(active[side]==affect.Index && hp.HpV<0)
    react(side,hp.HpLeft<=0?"DEAD":critical?"BEAT_DOWN":miss?"MISS":"UNDER_ATTACK");
   if(miss) {floatLayer.createHPNumber("miss",0,3,side);return;}
   var count:int=multipleHits?Math.max(1,hp.HitTimes):1;
   var delta:int=Math.floor(hp.HpV/count);
   var number:String=(delta>0?"+":"")+delta;
   if(!selfDamage && (affect.RestrainType==-3 || affect.RestrainType==-2))number="抵抗"+number;
   if(!selfDamage && (affect.RestrainType==2 || affect.RestrainType==3))number="克制"+number;
   for(var hit:int=0;hit<count;hit++)floatLayer.createHPNumber(number,hit*5,delta>0?2:1,side,critical);
   audit.push({event:eventIndex,floatTarget:side,hits:count,perHit:delta});
  }
  private function showResult():void {
   // TaskBuilder maps 1 to defeat, 2 to victory, and 3 to fleeing (no win/lose panel).
   if(result!=1 && result!=2)return;
   var panel:Object=make("com.QQ.angel.plugs.combatSys.result.ui."+(result==2?"PKVictoryPanelUI":"PKLosePanelUI"));
   // The recording has no avatar outfits. Reuse the native result title without empty avatar cards.
   // Bundled PK panels: frame 64, depth 63 (child 5) is title symbol 769 / 889.
   panel.gotoAndStop(64);
   var title:DisplayObject=panel.getChildAt(5);
   addChild(title);
   audit.push({event:eventIndex,result:result,panel:result==2?"victory":"defeat"});
  }
  private function playAttack(item:Object):void {
   floatLayer.deleteAllNm();
   // CombatPlayFightState clears the prompt once the round's movie starts.
   if(roundOpen) {roundOpen=false;prompt.hidden();}
   var side:int=item.side;var attack:Object=item.attack;
   // These are protocol action kinds, not skill IDs. Type 5 has no cast branch in the native converter.
   if(attack.SkillType==2) {
    selectPet(side,attack.SkillId);
    log("<font color='#FF5644'>【"+plan.names[side]+"】</font>召唤了"+petName(side)+"！");return;
   }
   if(attack.SkillType==5) {
    for each(var extra:Object in attack.AttackAffects)supplementalAffects.push({item:item,affect:extra});
    audit.push({event:eventIndex,supplemental:true});return;
   }
   if(attack.SkillType==4) {
    var leaving:MovieClip=pets[side];
    waitFor(leaving,"BTS_END",function():void {
     leaving.gotoAndStop("BLANK");
     floatLayer.createHPNumber("逃跑成功！",0,3,side);
     var smoke:MovieClip=place("ball",side,effects);
     waitFor(smoke,"EBALL_END",function():void {smoke.stop();effects.removeChild(smoke);});
     smoke.gotoAndStop("BALL_SMOKE");
    });
    leaving.gotoAndStop("BTS");return;
   }
   if(active[side]!=attack.OffenseIndex || active[1-side]!=attack.DefenseIndex)
    throw new Error("Active pet does not match recorded action");
   for(var f:int=0;f<2;f++) {
    var target:Object=plan.teams[f][active[f]-1];var prefix:String=f==side?"My":"Other";
    target.flags=[];
    if(attack[prefix+"Proxy"])target.flags.push(14);
    if(attack[prefix+"Detreat"])target.flags.push(attack[prefix+"Detreat"]>=100?21:15);
    if(attack[prefix+"Intensify"])target.flags.push(16);
    if(attack[prefix+"Imbuff"])target.flags.push(17);
    if(attack[prefix+"Imdebuff"])target.flags.push(18);
    if(attack[prefix+"UsePp"])target.flags.push(19);
    if(attack[prefix+"Imexpel"])target.flags.push(20);
   }
   refreshUI();
   var first:Object=attack.AttackAffects.length>0?attack.AttackAffects[0]:null;
   // ActionHitSegment/ActionMagicSegment.getText suffixes, keyed by miss, critical and RestrainType.
   var restrain:String=String(first?first.RestrainType:0);
   var suffix:String=attack.IsMiss?"，可惜没有命中！":"";
   if(!attack.IsMiss && !attack.IsShaut && restrain=="0")suffix="！";
   var suffixes:Object=attack.IsShaut?{"0":"，暴击了！","-2":"，暴击但被抵抗了。","-3":"，暴击但被强力抵抗了！","2":"，暴击并克制了对方！！","3":"，暴击并双重克制了对方！！！"}:{"-2":"，被抵抗了。","-3":"，被强力抵抗了！","2":"，克制了对方！","3":"，双重克制了对方！！"};
   if(suffixes[restrain])suffix+=suffixes[restrain];
   log(petName(side)+"使用了<font color='#72C0F3'>【"+item.skill.name+"】</font>"+suffix);
   for(var affectIndex:int=1;affectIndex<attack.AttackAffects.length;affectIndex++)
    supplementalAffects.push({item:item,affect:attack.AttackAffects[affectIndex]});
   var actor:MovieClip=pets[side];var effect:MovieClip=place(item.effect,side,effects);
   petLayer.setChildIndex(actor,petLayer.numChildren-1);
   effect.visible=false;
   var magic:Boolean=item.skill.attackType==1;
   var hitApplied:Boolean=false;
   var hit:Function=function(event:Event=null):void {
    if(hitApplied)return;
    hitApplied=true;
    if(first && first.Id!=attack.OffenseId)applyAffect(item,first,true,false);
    if(!first || first.HpVar.HpV==0 || first.Id==attack.OffenseId) {
     react(1-side,attack.IsMiss?"MISS":"UNDER_ATTACK");
     if(attack.IsMiss)floatLayer.createHPNumber("miss",0,3,1-side);
    }
    audit.push({event:eventIndex,hitEvent:event?event.type:"effect end without hit marker"});
   };
   effect.addEventListener(magic?"EMAGIC_HIT":"EATTACK_HIT",hit);
   waitFor(effect,magic?"EMAGIC_END":"EATTACK_END",function():void {
    hit();effect.removeEventListener(magic?"EMAGIC_HIT":"EATTACK_HIT",hit);
    if(first && first.Id!=attack.OffenseId)commitHp(first);
    if(first && first.Id!=attack.OffenseId && first.HpVar.HpLeft<=0 && first.HpVar.HpV<0)log(petName(1-side)+"战败了！");
    effect.stop();effects.removeChild(effect);
   });
   waitFor(actor,magic?"MAGIC_END":"ATTACK_END",function():void {
    actor.gotoAndStop("IDLE");
    if(first && first.Id==attack.OffenseId)applyAffect(item,first,false,true,true);
   });
   waitFor(actor,magic?"MAGIC_START":"ATTACK_HIT",function():void {effect.visible=true;effect.gotoAndPlay(1);});
   if(magic) {
    waitFor(effect,"ESCAES_END",function():void {actor.gotoAndStop("MAGIC_FOCUS");});
    waitFor(effect,"EMAGIC_FOCUS_END",function():void {actor.gotoAndStop("MAGIC_END");});
   }
   actor.gotoAndStop(magic?"MAGIC_START":"ATTACK");
  }
 }
}
