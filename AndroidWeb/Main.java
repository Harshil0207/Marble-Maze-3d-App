package com.oakorbit.marblemaze3d.web;
import android.app.Activity;
import android.content.Intent;
import android.net.Uri;
import android.os.Bundle;
import android.view.*;
import android.webkit.*;
import android.util.Log;
import java.io.*;
import java.nio.charset.StandardCharsets;

public class Main extends Activity {
    static final String ORIGIN="https://appassets.androidplatform.net";
    WebView web;
    ValueCallback<Uri[]> picker;
    String save;
    View full;
    WebChromeClient.CustomViewCallback callback;

    private void immersive(){
        getWindow().getDecorView().setSystemUiVisibility(5894);
    }
    public void onWindowFocusChanged(boolean focused){
        super.onWindowFocusChanged(focused);
        if(focused) immersive();
    }
    protected void onCreate(Bundle state){
        super.onCreate(state);
        web=new WebView(this);
        web.setBackgroundColor(0xff241912);
        setContentView(web);
        immersive();
        WebSettings s=web.getSettings();
        s.setJavaScriptEnabled(true);
        s.setDomStorageEnabled(true);
        s.setAllowFileAccess(false);
        s.setAllowContentAccess(false);
        s.setMediaPlaybackRequiresUserGesture(false);
        web.setWebViewClient(new WebViewClient(){
            public boolean shouldOverrideUrlLoading(WebView v,WebResourceRequest r){
                return !(ORIGIN+"/index.html").equals(r.getUrl().toString());
            }
            public WebResourceResponse shouldInterceptRequest(WebView v,WebResourceRequest req){
                Uri u=req.getUrl();
                String path=u.getPath();
                if(u.toString().startsWith(ORIGIN+"/") && path!=null && !path.contains("..")){
                    String ext=MimeTypeMap.getFileExtensionFromUrl(u.toString());
                    String mime=MimeTypeMap.getSingleton().getMimeTypeFromExtension(ext);
                    if(ext.equals("js")) mime="application/javascript";
                    if(ext.equals("woff2")) mime="font/woff2";
                    try{return new WebResourceResponse(mime,null,getAssets().open(path.substring(1)));}
                    catch(IOException e){Log.e("Maze","Missing "+path);}
                }
                return new WebResourceResponse("text/plain","UTF-8",null);
            }
        });
        web.addJavascriptInterface(new Object(){
            @JavascriptInterface public void exportSave(String json){
                runOnUiThread(()->{
                    save=json;
                    try { startActivityForResult(new Intent(Intent.ACTION_CREATE_DOCUMENT)
                        .addCategory(Intent.CATEGORY_OPENABLE).setType("application/json")
                        .putExtra(Intent.EXTRA_TITLE,"marble-maze-save.json"),2); } catch(android.content.ActivityNotFoundException e){ save=null; android.widget.Toast.makeText(Main.this,"No document picker available",1).show(); }
                });
            }
        },"AndroidMaze");
        web.setWebChromeClient(new WebChromeClient(){
            public boolean onConsoleMessage(ConsoleMessage m){
                Log.println(m.messageLevel()==ConsoleMessage.MessageLevel.ERROR?Log.ERROR:Log.INFO,"Maze",m.message());
                return true;
            }
            public boolean onShowFileChooser(WebView v,ValueCallback<Uri[]> reply,FileChooserParams p){
                if(picker!=null)picker.onReceiveValue(null);
                picker=reply;
                Intent intent=p.createIntent();
                if(!"audio/*".equals(intent.getType()))intent.setType("*/*");
                try { startActivityForResult(intent,1); } catch(android.content.ActivityNotFoundException e){ picker=null; reply.onReceiveValue(null); android.widget.Toast.makeText(Main.this,"No file picker available",1).show(); }
                return true;
            }
            public void onShowCustomView(View view,CustomViewCallback cb){
                full=view;callback=cb;
                addContentView(view,new ViewGroup.LayoutParams(-1,-1));
                immersive();
            }
            public void onHideCustomView(){
                if(full!=null){
                    ((ViewGroup)full.getParent()).removeView(full);
                    full=null;callback.onCustomViewHidden();
                }
            }
        });
        web.loadUrl(ORIGIN+"/index.html");
    }
    protected void onActivityResult(int req,int result,Intent data){
        super.onActivityResult(req,result,data);
        if(req==1 && picker!=null){
            picker.onReceiveValue(WebChromeClient.FileChooserParams.parseResult(result,data));
            picker=null;
        }
        if(req==2){
            String pending=save;
            save=null;
            if(result!=RESULT_OK || pending==null) return;
            try{
                if(data==null || data.getData()==null) throw new IOException();
                try(OutputStream out=getContentResolver().openOutputStream(data.getData(),"wt")){
                    if(out==null) throw new IOException();
                    out.write(pending.getBytes(StandardCharsets.UTF_8));
                }
                android.widget.Toast.makeText(this,"Save exported",0).show();
            }catch(IOException | RuntimeException e){android.widget.Toast.makeText(this,"Save export failed",1).show();}
        }
    }
    public void onBackPressed(){
        web.evaluateJavascript("document.querySelector('#ui')?.dataset.page==='home' ? 'home' : (window.dispatchEvent(new KeyboardEvent('keydown',{key:'Escape',code:'Escape'})), 'handled')",
            result->{if("\"home\"".equals(result))moveTaskToBack(true);});
    }
    protected void onPause(){web.onPause();super.onPause();}
    protected void onResume(){super.onResume();web.onResume();}
    protected void onDestroy(){web.destroy();super.onDestroy();}
}